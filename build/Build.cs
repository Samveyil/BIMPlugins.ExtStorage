using BIMPlugins.Nuke;
using Nuke.Common;
using Nuke.Common.ProjectModel;

public class Build : BIMPluginsBuild
{
    protected override int MajorVersion => 0;
    protected override int MinorVersion => 8;
    protected override int MaintenanceVersion => 0;

    [Solution("BIMPlugins.ExtStorage.sln")]
    protected override Solution Solution { get; }

    [Parameter("Name of the project to build")]
    protected override string ProjectName { get; } = "BIMPlugins.ExtStorage";

    public static int Main() => Execute<Build>(x => x.Compile);
}
