using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.BOX.Shell.Hybrid;

[DataContract(Name = "AppDataHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
internal class AppDataHybrid : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string AriaLabelField;

	private string BackgroundColorField;

	private string BrandBarTextField;

	private string CollectorIdField;

	private string FontIconCssField;

	private string IconFullUrlField;

	private string IdField;

	private bool IsNewGroupField;

	private string LaunchFullUrlField;

	private AppTileSizeHybrid SizeField;

	private string TargetWindowField;

	private string TitleField;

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
	internal string AriaLabel
	{
		get
		{
			return AriaLabelField;
		}
		set
		{
			AriaLabelField = value;
		}
	}

	[DataMember]
	internal string BackgroundColor
	{
		get
		{
			return BackgroundColorField;
		}
		set
		{
			BackgroundColorField = value;
		}
	}

	[DataMember]
	internal string BrandBarText
	{
		get
		{
			return BrandBarTextField;
		}
		set
		{
			BrandBarTextField = value;
		}
	}

	[DataMember]
	internal string CollectorId
	{
		get
		{
			return CollectorIdField;
		}
		set
		{
			CollectorIdField = value;
		}
	}

	[DataMember]
	internal string FontIconCss
	{
		get
		{
			return FontIconCssField;
		}
		set
		{
			FontIconCssField = value;
		}
	}

	[DataMember]
	internal string IconFullUrl
	{
		get
		{
			return IconFullUrlField;
		}
		set
		{
			IconFullUrlField = value;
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
	internal bool IsNewGroup
	{
		get
		{
			return IsNewGroupField;
		}
		set
		{
			IsNewGroupField = value;
		}
	}

	[DataMember]
	internal string LaunchFullUrl
	{
		get
		{
			return LaunchFullUrlField;
		}
		set
		{
			LaunchFullUrlField = value;
		}
	}

	[DataMember]
	internal AppTileSizeHybrid Size
	{
		get
		{
			return SizeField;
		}
		set
		{
			SizeField = value;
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
}
