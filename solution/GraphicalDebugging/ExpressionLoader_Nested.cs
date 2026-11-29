//------------------------------------------------------------------------------
// <copyright file="ExpressionLoader_Nested.cs">
//     Copyright (c) Adam Wulkiewicz.
// </copyright>
//------------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace GraphicalDebugging
{
    partial class ExpressionLoader
    {
        // Visualizes elements stored in a container nested up to three levels.
        //
        // The XML element looks like this:
        //
        // <NestedGeometry Type="std::vector&lt;std::vector&lt;MyPolygon&gt; &gt;">
        //   <Containers>
        //     <Container><Name>(*this)</Name></Container>
        //     <Container><Name>(*this)</Name></Container>
        //   </Containers>
        //   <Depths>
        //     <Container><Name>zs</Name></Container>
        //   </Depths>
        // </NestedGeometry>
        //
        // <Containers> describes the chain of containers from the watched
        // variable down to the geometry. <Depths> describes an optional chain
        // of depth containers (1, 2 or 3 levels). The depth chain is matched to
        // the container chain from the outside:
        //   depth level 0 -> container level 0
        //   depth level 1 -> container level 1
        //   depth level 2 -> container level 2
        // If the depth chain is shorter than the container chain, the deepest
        // available depth value is broadcast to the deeper container levels.
        class UserNestedGeometry : RangeLoader<ExpressionDrawer.DrawablesContainer>
        {
            public class LoaderCreator : ExpressionLoader.ILoaderCreator
            {
                public LoaderCreator(ITypeMatcher typeMatcher,
                                     List<ClassScopeExpression> containerExprs,
                                     List<ClassScopeExpression> depthExprs)
                {
                    this.typeMatcher = typeMatcher;
                    this.containerExprs = containerExprs;
                    this.depthExprs = depthExprs;
                }

                public bool IsUserDefined() { return true; }
                public Kind Kind() { return ExpressionLoader.Kind.NestedGeometry; }

                public Loader Create(Loaders loaders, Debugger debugger, string name, string type, string id)
                {
                    if (!typeMatcher.MatchType(type, id))
                        return null;

                    if (containerExprs.Count < 1 || containerExprs.Count > 3)
                        return null;
                    if (depthExprs.Count > 3)
                        return null;

                    List<ClassScopeExpression> containers = new List<ClassScopeExpression>(containerExprs.Count);
                    foreach (ClassScopeExpression expr in containerExprs)
                        containers.Add(expr.DeepCopy());

                    List<ClassScopeExpression> depths = new List<ClassScopeExpression>(depthExprs.Count);
                    foreach (ClassScopeExpression expr in depthExprs)
                        depths.Add(expr.DeepCopy());

                    return new UserNestedGeometry(loaders, containers, depths);
                }

                readonly ITypeMatcher typeMatcher;
                readonly List<ClassScopeExpression> containerExprs;
                readonly List<ClassScopeExpression> depthExprs;
            }

            private UserNestedGeometry(Loaders loaders,
                                       List<ClassScopeExpression> containerExprs,
                                       List<ClassScopeExpression> depthExprs)
            {
                this.loaders = loaders;
                this.containerExprs = containerExprs;
                this.depthExprs = depthExprs;
            }

            public override Geometry.Traits GetTraits(MemoryReader mreader, Debugger debugger,
                                                      string name)
            {
                return new Geometry.Traits(3, Geometry.CoordinateSystem.Cartesian, Geometry.Unit.None);
            }

            public override ExpressionDrawer.IDrawable Load(MemoryReader mreader, Debugger debugger,
                                                            string name, string type,
                                                            LoadCallback callback)
            {
                ExpressionDrawer.DrawablesContainer result = new ExpressionDrawer.DrawablesContainer();

                List<ClassScopeExpression> depths = GetEffectiveDepthExprs();

                DepthCursor depth = depths.Count > 0
                    ? CreateDepthCursor(debugger, depths, 0, name, type)
                    : null;

                bool ok = LoadLevel(mreader, debugger,
                                    name, type,
                                    0, depths,
                                    depth, null,
                                    result, callback);

                return ok ? result : null;
            }

            private List<ClassScopeExpression> GetEffectiveDepthExprs()
            {
                string depthName = ExpressionLoader.DepthOverride;
                if (string.IsNullOrEmpty(depthName))
                    return depthExprs;

                // The watch row's Depth overrides the outermost depth container.
                // The deeper levels still come from the XML <Depths> chain.
                List<ClassScopeExpression> depths = new List<ClassScopeExpression>(depthExprs.Count + 1);
                depths.Add(new ClassScopeExpression(depthName));
                for (int i = 1; i < depthExprs.Count; ++i)
                    depths.Add(depthExprs[i]);
                return depths;
            }

            private bool LoadLevel(MemoryReader mreader, Debugger debugger,
                                   string parentName, string parentType,
                                   int level,
                                   List<ClassScopeExpression> depths,
                                   DepthCursor depth, double? z,
                                   ExpressionDrawer.DrawablesContainer result,
                                   LoadCallback callback)
            {
                ClassScopeExpression containerExpr = containerExprs[level];
                containerExpr.Reinitialize(debugger, parentName, parentType);
                string containerName = containerExpr.GetString(parentName);
                string containerType = debugger.GetValueType(containerName);
                if (Util.Empty(containerType))
                    return false;

                ContainerLoader container = loaders.FindByType(ExpressionLoader.Kind.Container,
                                                               containerName, containerType) as ContainerLoader;
                if (container == null)
                    return false;

                container.ElementInfo(containerName, containerType,
                                      out string elementName, out string elementType);
                if (Util.Empty(elementType))
                    return false;

                bool leafLevel = level + 1 >= containerExprs.Count;
                int index = 0;

                return container.ForEachElement(debugger, containerName,
                    delegate (string elName)
                    {
                        int i = index++;

                        DepthCursor nextDepth = depth;
                        double? nextZ = z;

                        if (depth != null)
                        {
                            if (depth.Size <= 0 || i >= depth.Size)
                            {
                                // The depth container is shorter than the data
                                // container: missing entries default to Z = 0.
                                nextDepth = null;
                                nextZ = 0.0;
                            }
                            else if (level + 1 == depths.Count)
                            {
                                // The last depth level is a scalar value.
                                double dz = 0.0;
                                if (!debugger.TryLoadDouble(depth.Name + "[" + i + "]", out dz))
                                    dz = 0.0;
                                nextDepth = null;
                                nextZ = dz;
                            }
                            else
                            {
                                // The depth element at this index is itself a
                                // container; descend into it.
                                string depthElement = depth.Name + "[" + i + "]";
                                nextDepth = CreateDepthCursor(debugger, depths, level + 1,
                                                              depthElement, depth.ElementType);
                                nextZ = null;
                            }
                        }

                        if (leafLevel)
                        {
                            DrawableLoader leaf = loaders.FindByType(OnlyGeometries,
                                                                     elName, elementType) as DrawableLoader;
                            if (leaf == null)
                                return false;

                            ExpressionDrawer.IDrawable drawable = ExpressionLoader.WithoutDepthOverride(
                                () => leaf.Load(mreader, debugger, elName, elementType, callback));
                            if (drawable == null)
                                return false;

                            if (nextZ.HasValue)
                                ExpressionDrawer.ApplyZ(drawable, nextZ.Value);
                            else if (depths.Count > 0)
                                ExpressionDrawer.ApplyZ(drawable, 0.0);

                            result.Add(drawable);
                            callback();
                            return true;
                        }

                        return LoadLevel(mreader, debugger,
                                         elName, elementType,
                                         level + 1, depths,
                                         nextDepth, nextZ,
                                         result, callback);
                    });
            }

            private DepthCursor CreateDepthCursor(Debugger debugger,
                                                  List<ClassScopeExpression> depths,
                                                  int level,
                                                  string parentName, string parentType)
            {
                if (level < 0 || level >= depths.Count)
                    return null;

                ClassScopeExpression expr = depths[level];
                expr.Reinitialize(debugger, parentName, parentType);
                string depthName = expr.GetString(parentName);
                string depthType = debugger.GetValueType(depthName);
                if (Util.Empty(depthType))
                    return null;

                ContainerLoader depthLoader = loaders.FindByType(ExpressionLoader.Kind.Container,
                                                                 depthName, depthType) as ContainerLoader;
                if (depthLoader == null)
                    return null;

                depthLoader.ElementInfo(depthName, depthType,
                                        out string elementName, out string elementType);
                if (Util.Empty(elementType))
                    return null;

                DepthCursor cursor = new DepthCursor();
                cursor.Name = depthName;
                cursor.ElementType = elementType;
                cursor.Size = depthLoader.LoadSize(debugger, depthName);
                return cursor;
            }

            class DepthCursor
            {
                public string Name;
                public string ElementType;
                public int Size;
            }

            readonly Loaders loaders;
            readonly List<ClassScopeExpression> containerExprs;
            readonly List<ClassScopeExpression> depthExprs;
        }
    }
}
