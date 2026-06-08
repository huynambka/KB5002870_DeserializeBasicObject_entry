using System.Runtime.InteropServices;

namespace Microsoft.Office.CompliancePolicy.Classification;

[CoClass(typeof(MicrosoftFingerprintCreator))]
[ComImport]
[Guid("67F2E67D-1231-4F95-A1ED-D31364A5862C")]
public interface IMicrosoftFingerprintCreator : IFingerprintCreator
{
}
