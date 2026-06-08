using System.ComponentModel;

namespace Microsoft.Office.Web.Common.Flighting;

public interface IEnableableSetting
{
	[DefaultValue(false)]
	bool Enabled { get; }
}
