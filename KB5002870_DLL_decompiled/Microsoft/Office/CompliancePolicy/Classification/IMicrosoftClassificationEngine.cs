using System.Runtime.InteropServices;

namespace Microsoft.Office.CompliancePolicy.Classification;

[CoClass(typeof(MicrosoftClassificationEngine))]
[ComImport]
[Guid("6475565D-98F7-4362-8B1A-BB0AD3D3EB33")]
public interface IMicrosoftClassificationEngine : ICAClassificationEngine
{
}
