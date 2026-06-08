using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public sealed class LinkTableAction
{
	private PushedDataInfo.LinkTableType type;

	public PushedDataInfo.LinkTableType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public LinkTableAction()
	{
		type = PushedDataInfo.LinkTableType.None;
	}
}
