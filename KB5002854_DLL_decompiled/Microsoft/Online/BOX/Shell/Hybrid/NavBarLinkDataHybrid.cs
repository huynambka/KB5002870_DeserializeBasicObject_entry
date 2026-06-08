using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.BOX.Shell.Hybrid;

[DataContract(Name = "NavBarLinkDataHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
internal class NavBarLinkDataHybrid : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string IdField;

	private string TargetWindowField;

	private string TextField;

	private string TitleField;

	private string UrlField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	internal string Id
	{
		get
		{
			return IdField;
		}
		set
		{
			IdField = value;
		}
	}

	[DataMember]
	internal string TargetWindow
	{
		get
		{
			return TargetWindowField;
		}
		set
		{
			TargetWindowField = value;
		}
	}

	[DataMember]
	internal string Text
	{
		get
		{
			return TextField;
		}
		set
		{
			TextField = value;
		}
	}

	[DataMember]
	internal string Title
	{
		get
		{
			return TitleField;
		}
		set
		{
			TitleField = value;
		}
	}

	[DataMember]
	internal string Url
	{
		get
		{
			return UrlField;
		}
		set
		{
			UrlField = value;
		}
	}
}
