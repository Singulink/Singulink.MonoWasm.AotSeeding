namespace Singulink.MonoWasm.AotSeeding.PackageTests.Infrastructure;

/// <summary>
/// Where a <see cref="MockApp"/> imports the build files of the package's former ID, Singulink.WasmAotSeeding, relative to this package's.
/// </summary>
public enum FormerPackage
{
    /// <summary>
    /// Not at all.
    /// </summary>
    None,

    /// <summary>
    /// Before this package's, as NuGet does when the former package comes first.
    /// </summary>
    Before,

    /// <summary>
    /// After this package's.
    /// </summary>
    After,
}
