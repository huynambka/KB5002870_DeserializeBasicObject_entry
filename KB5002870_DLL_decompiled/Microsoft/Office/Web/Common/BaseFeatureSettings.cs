namespace Microsoft.Office.Web.Common;

public abstract class BaseFeatureSettings : IFeatureSettings
{
	public abstract bool BaseDocumentRequiresVersion { get; }
}
