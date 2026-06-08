using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Portal;

[DataContract]
internal class SuiteNavLink
{
	[DataMember]
	public string Id;

	[DataMember]
	public string Text;

	[DataMember]
	public string Title;

	[DataMember]
	public string Url;

	public SuiteNavLink(string Id = null, string Text = null, string Title = null, string Url = null)
	{
		this.Id = Id;
		this.Text = Text;
		this.Title = Title;
		this.Url = Url;
	}
}
