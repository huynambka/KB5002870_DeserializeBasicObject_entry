using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

[DataContract]
public abstract class ConversionSettings
{
	internal abstract Dictionary<string, string> ToDictionary();
}
