# Graphical Debugging
### Extension for Visual Studio

[![VS Marketplace](https://vsmarketplacebadges.dev/version-short/AdamWulkiewicz.GraphicalDebugging.svg)](https://marketplace.visualstudio.com/items?itemName=AdamWulkiewicz.GraphicalDebugging)
[![Installs](https://vsmarketplacebadges.dev/installs-short/AdamWulkiewicz.GraphicalDebugging.svg)](https://marketplace.visualstudio.com/items?itemName=AdamWulkiewicz.GraphicalDebugging)
[![Rating](https://vsmarketplacebadges.dev/rating-short/AdamWulkiewicz.GraphicalDebugging.svg)](https://marketplace.visualstudio.com/items?itemName=AdamWulkiewicz.GraphicalDebugging)
![License](https://img.shields.io/github/license/awulkiew/graphical-debugging.svg)
[![Donate](https://img.shields.io/badge/Donate-_-yellow.svg)](https://awulkiew.github.io/donate)

This extension allows to display graphical representation of C++ and C# variables during debugging.

![Graphical Debugging](images/graphical_debugging.png)

It supports Boost.Geometry and Boost.Polygon models, Boost.Variant, STL/Boost containers of values and points, C-style arrays, C# arrays, List and LinkedList as well as user-defined geometry types. The extension has the following components:

* **Debugger visualizers** for Boost.Array, Boost.CircularBuffer, Boost.Container, Boost.Geometry, Boost.MPL, Boost.Polygon, Boost.Tuple and Boost.Variant
* **Geometry Watch** tool window displaying geometries in a common coordinate system, e.g. Boost.Geometry, Boost.Polygon polygons, etc.
* **Graphical Watch** tool window displaying graphical representation of variables, e.g. Boost.Geometry models, Boost.Gil images, vectors of values, etc.
* **Plot Watch** tool window displaying plot representation of variables, e.g. vector of doubles, array of pairs, etc.

Feel free to report bugs, propose features and create pull requests. Any help is appreciated.

#### Download

You can download this extension from [Visual Studio Marketplace](https://marketplace.visualstudio.com/items?itemName=AdamWulkiewicz.GraphicalDebugging) or [GitHub](https://github.com/awulkiew/graphical-debugging/releases).

#### Supported Versions

Visual Studio 2013, 2015, 2017 and 2019 - [version 0.34](https://github.com/awulkiew/graphical-debugging/releases/tag/v0.34) or [newer version backported by Murkas94](https://github.com/Murkas94/graphical-debugging-pre-vs2022/releases)

Visual Studio 2022 - [version 0.50 and newer](https://github.com/awulkiew/graphical-debugging/releases)

Visual Studio 2026 - version 0.60 and newer (the VSIX manifest uses a lower bound of 17.0; Visual Studio 2026 evaluates only the lower bound)

#### Instructions

1. place a breakpoint somewhere in the code
2. start debugging
3. after a breakpoint hit enable the tool window from the menu
   * **View**->**Other Windows**->**Geometry Watch**
   * **View**->**Other Windows**->**Graphical Watch**
   * **View**->**Other Windows**->**Plot Watch**
4. write the name of a variable in an edit box on the list

#### Debugger visualizers

![Watch](images/natvis_watch.png)

Supported:

* Boost.Array: `array`
* Boost.CircularBuffer: `circular_buffer`
* Boost.Container: `vector`, `static_vector`
* Boost.Geometry:
  * `de9im`: `mask`, `matrix`, `static_mask`
  * `index`: `rtree`
  * `model`: `point`, `point_xy`, `box`, `segment`, `referring_segment`, `linestring`, `polygon`, `multi_point`, `multi_linestring`, `multi_polygon`, `nsphere`
* Boost.MPL: `int_`, `size_t`, `integral_c`, `vector`, `vector_c`
* Boost.Polygon: `point_data`, `interval_data`, `segment_data`, `rectangle_data`, `polygon_data`, `polygon_with_holes_data`
* Boost.Tuple: `tuple`
* Boost.Variant: `variant`

#### Geometry Watch

Watch window displaying graphical representation of variables in a single image. This allows to compare the variables easily. Variables can be of any supported type (see below) representing a geometrical object, e.g. point, polygon, ray, container of complex numbers, etc.

![Geometry Watch](images/geometry_watch.png)

Geometries in spherical_equatorial and geographic coordinate systems are displayed in a way allowing to see what coordinates were used to define a geometry. Note that various libraries may require coordinates in a certain range. This extension tries to display any coordinates as good as possible.

Segments may be densified in order to reflect the curvature of the globe. This behavior is enabled by default but can be disabled in **Tools**->**Options**->**Graphical Debugging**->**Geometry Watch**.

![Geometry Watch Spherical](images/geometry_watch_sph.png)

where geometries are Boost.Geometry types:

    polygon_sd_t poly_sd{{{-100, 0},{100, 0},{100, 50},{-100, 50},{-100, 0}},
                         {{-150, 10},{-150, 20},{150, 20},{150, 10},{-150, 10}}};
    multi_polygon_sd_t mpoly_sd{{{{0, 0},{90, 10},{170, 20},{-170, 30},{-150, 60}},
                                 {{0, 10},{-15, 20},{-50, 50},{0, 60}}}};
    multi_point_sd_t mpt_sd{{0, 0},{90, 10},{170, 20},{-170, 30}};

#### Graphical Watch

Watch window displaying graphical representations of variables in a list. Each variable is placed and visualized in a separate row. Variables can be of any supported type (see below) incl. images (see below).

![Graphical Watch](images/graphical_watch.png)

Geometries in spherical_equatorial and geographic coordinate systems are displayed in a convenient, compact way.

Segments may be densified in order to reflect the curvature of the globe. This behavior is enabled by default but can be disabled in **Tools**->**Options**->**Graphical Debugging**->**Graphical Watch**.

![Graphical Watch Spherical](images/graphical_watch_sph.png)

where

    polygon_sd_t poly_sd{{{-100, 0},{100, 0},{100, 50},{-100, 50},{-100, 0}},
                         {{-150, 10},{-150, 20},{150, 20},{150, 10},{-150, 10}}};
    multi_polygon_sd_t mpoly_sd{{{{0, 0},{90, 10},{170, 20},{-170, 30},{-150, 60}},
                                 {{0, 10},{-15, 20},{-50, 50},{0, 60}}}};
    multi_point_sd_t mpt_sd{{0, 0},{90, 10},{170, 20},{-170, 30}};

#### Plot Watch

Watch window displaying plot representation of variables in a single image. Type of plot can be set in **Options**. Variables can be of any supported type (see below) representing a container of values or points incl. complex and pair.

![Plot Watch](images/plot_watch.png)

#### Supported types

* Containers of values convertible to double, points and other geometries
  * C-style array
  * Pointer to elements with size specifier e.g.: `ptr,5`
  * Sequence of containers of point coordinates e.g.: `vec_x;vec_y`
  * STL: `array`, `vector`, `deque`, `list`, `set`
  * Boost.Array: `array`
  * Boost.CircularBuffer: `circular_buffer`
  * Boost.Container: `vector`, `static_vector`
  * C#: array, `List`, `LinkedList`,  `IList`, `IEnumerable`
  * VB: array, `List` (containers of values only)
  * user-defined containers (see below)
* 2D cartesian geometries
  * Boost.Geometry: `point`, `point_xy`, `box`, `segment`, `referring_segment`, `linestring`, `polygon`, `multi_point`, `multi_linestring`, `multi_polygon`, `nsphere`
  * Boost.Polygon: `point_data`, `segment_data`, `rectangle_data`, `polygon_data`, `polygon_with_holes_data`
  * STL: `pair`
  * user-defined geometry types (see below)
* Non-cartesian geometries (spherical_equatorial and geographic)
  * Boost.Geometry: `point`, `box`, `segment`, `referring_segment`, `linestring`, `polygon`, `multi_point`, `multi_linestring`, `multi_polygon`, `nsphere`
* Spatial indexes
  * Boost.Geometry: `rtree`
* Complex numbers
  * STL: `complex`
* Values
  * STL: `chrono::duration` (incl. aliases, e.g. `chrono::milliseconds`, `chrono::seconds`, etc.)
* Images
  * Boost.Gil: `image` (incl. aliases, e.g. `rgb8_image_t`, `abgr16_image_t`, `cmyk32_image_t`, `rgb64f_planar_image_t`, etc.)
* Variants of geometries
  * Boost.Variant: `variant`

#### User-defined types

The extension offers support for the following user-defined geometries for both C++ and C# types:

  * `Box` (aka rectangle)
  * `Line`
  * `Linestring`
  * `MultiLinestring`
  * `MultiPoint`
  * `MultiPolygon`
  * `Point`
  * `Polygon` (polygon with holes)
  * `Ray`
  * `Ring` (polygon without holes)  
  * `Segment`

as well as user defined containers for C++:

  * `Array`
  * `LinkedList`

They can be defined in XML file similar to *.natvis file. Path to this file can be set in options under **Tools**->**Options**->**Graphical Debugging**->**General**. An example XML file defining C++ types `MyPoint`, `MyRing` and `MyPolygon` in global namespace might look like this:

```
<?xml version="1.0" encoding="utf-8"?>
<GraphicalDebugging>

  <Point Id="MyPoint">
    <Coordinates>
      <X>x</X>
      <Y>y</Y>
    </Coordinates>
  </Point>

  <Ring Id="MyRing">
    <Points>
      <Array>
        <Pointer>points_ptr</Pointer>
        <Size>points_size</Size>
      </Array>
    </Points>
  </Ring>

  <Polygon Id="MyPolygon">
    <ExteriorRing>
      <Name>outer</Name>
    </ExteriorRing>
    <InteriorRings>
      <Container>
        <Name>inners</Name>
      </Container>
    </InteriorRings>
  </Polygon>

</GraphicalDebugging>
```

`Point`, `Box` defined with `Coordinates`/`CoordinatesDimensions`, `Segment`, `Ray` and `Line` accept an optional `Scale` attribute, e.g. `Scale="1e-6"`. The extension multiplies the coordinates it reads by this factor, which is useful for integer coordinates stored in scaled units (e.g. 1 nm), so no data has to be converted in the debugged program and the XML expressions do not have to contain arithmetic. Geometries made of points inherit the `Scale` of their `Point` definition.

The VSIX also bundles `orcaslicer.xml` as the default C++ user types file. Leave the C++ user types path empty (the default) to use it; select a file in the options to override it. This makes the extension usable with OrcaSlicer without having to locate the XML separately.

Current limitations:

  * only one entry per type
  * in C# elements stored in containers has to be ValueTypes, Points and Boxes has to be structs

See more [examples at GitHub](https://github.com/awulkiew/graphical-debugging/tree/master/examples).

#### 3D (2.5D) visualization

User-defined geometries can carry Z coordinates. When any loaded point has a Z coordinate, Geometry Watch and Graphical Watch switch to an orthographic 2.5D projection and fit the whole scene, including the Z extent.

- `<Z>` inside `<Point><Coordinates>`: true 3D point coordinate. It is a point coordinate, so `Scale` applies to it.
- `<Z>` child of `Point`/`Linestring`/`Ring`/`Polygon`/`Multi...`: constant Z for that geometry, in display units (not scaled by `Scale`).
- `<Depths>` on `MultiPoint`/`MultiLinestring`/`MultiPolygon`/`MultiGeometry`:
  `<Depths><Container><Name>zs</Name></Container></Depths>` reads `zs[i]` for element i. Missing entries, or no `<Depths>`, mean Z = 0.

`<Z>` and `zs` values are in display units; `Scale` is **not** applied to them. For OrcaSlicer this means `<Z>print_z</Z>` works directly (`print_z` is already in mm), while the Z of `Slic3r::Point3` is an `int64` coordinate and is scaled by `Scale` together with X/Y.

In the watch window: middle mouse drag rotates, Shift+left drag pans, mouse wheel zooms, and **Reset View** restores the default camera. Data without Z is rendered exactly as before.

#### Nested containers (up to 3 levels)

`<NestedGeometry>` visualizes a container nested up to three levels. It traverses the container chain and loads the leaf geometry (`Point`, `Linestring`, `Ring`, `Polygon`, `ExPolygon`, ...).

`<Containers>` lists the containers from the watched variable inward. Each entry is an expression relative to the previous element:

```xml
<NestedGeometry Type="std::vector&lt;std::vector&lt;MyPolygon&gt; &gt;">
  <Containers>
    <Container><Name>(*this)</Name></Container>
    <Container><Name>(*this)</Name></Container>
  </Containers>
  <Depths>
    <Container><Name>zs</Name></Container>
  </Depths>
</NestedGeometry>
```

`<Depths>` lists zero to three depth containers in the same outer-to-inner order. Depth level `i` matches container level `i`:

- if the depth chain is shorter than the container chain, the last available depth value is applied to all deeper elements (broadcast);
- a missing depth entry means Z = 0;
- a depth chain longer than the container chain cannot be indexed and means Z = 0;
- depth values are in display units and are not scaled by `Scale`.

For `std::vector<std::vector<ExPolygons>>` (three container levels, leaf `ExPolygon`) use three `<Container>` entries in `<Containers>`, and one/two/three entries in `<Depths>` for 1D/2D/3D `zs` respectively. In the 1D case one value is applied to the whole outer group; in the 2D case to a middle `ExPolygons` group; in the 3D case to one `ExPolygon`.

`Type` supports the `*` wildcard, which is useful for absorbing allocator template arguments, e.g. `Type="std::vector&lt;std::vector&lt;MyPolygon*"`. Check the **Type** column of the watch window if a type does not match.

#### Geometry Watch Depth column

Geometry Watch has an optional **Depth** column next to **Name**. It is a debugger expression evaluated in the current stack frame, so the geometry and the depth data do not have to be members of the same object:

```text
Name:  groups
Depth: zs
```

- If **Depth** is non-empty, it overrides the **outermost** depth container declared by the user type XML (`<Depths>` or the first level of `<NestedGeometry><Depths>`).
- Deeper depth levels still come from the XML chain. For a 2D/3D depth array the XML must contain two/three `<Container>` entries; the Depth column replaces the first one.
- If the XML has no `<Depths>` at all, a non-empty Depth column is treated as one depth level.
- If **Depth** is empty, the type's own `<Z>` / `<Depths>` is used (for example `Slic3r::Layer` already has `<Z>print_z</Z>`).
- If there is no depth data at all, Z stays as defined by the geometry (usually 0).
- The Depth column applies to user-defined container loaders (`NestedGeometry`, `MultiPoint`, `MultiLinestring`, `MultiPolygon`, `MultiGeometry`). A single `Point`/`Polygon`/`Linestring` should use `<Z>` in XML instead.
- Depth values are in display units and are not scaled by `Scale`.

This makes it possible to pair e.g. `std::vector<std::vector<ExPolygons>>` with a separate `std::vector<float>` depth variable without adding a wrapper struct.

#### Direct memory access

The extension attempts to obtain data through direct memory access if possible. From this feature benefit all supported containers of fundamental numeric types and geometries using such coordinate types. E.g.:
  * `int arr[5]`
  * `std::array<float, 5>`
  * `std::vector<double>`
  * `std::deque<std::pair<float> >`
  * `std::list<std::complex<double> >`
  * `boost::container::vector<int>`
  * `boost::geometry::model::linestring< boost::geometry::model::point<double, 2, boost::geometry::cs::cartesian> >`
  * `boost::polygon::polygon_data<int>`
  * `double[]` (C#)
  * etc.

This behavior is enabled by default but can be disabled in options under **Tools**->**Options**->**Graphical Debugging**->**General**

#### Zooming/cropping

Geometry Watch and Plot Watch has zooming/cropping feature. Mouse wheel can be used to zoom in/out as well.

![Geometry Watch Zoom](images/geometry_watch_zoom.png)

![Geometry Watch Zoomed](images/geometry_watch_zoomed.png)

#### Options

Options for each Watch can be found under **Tools**->**Options**->**Graphical Debugging**

![Plot Watch Various](images/plot_watch_various.png)
