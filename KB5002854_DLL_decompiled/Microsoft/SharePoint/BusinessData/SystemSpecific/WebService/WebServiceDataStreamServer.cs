using System.Collections;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class WebServiceDataStreamServer : DataStreamServer
{
	private object[] data;

	private IParameterCollection parameter;

	private int parameterIndex;

	private int indexOfCollection;

	private XmlWriter writer;

	private XmlSerializer xs;

	private ITypeDescriptor td;

	public WebServiceDataStreamServer()
	{
		writer = XmlWriter.Create(this, new XmlWriterSettings
		{
			CheckCharacters = false,
			Indent = false,
			NewLineHandling = NewLineHandling.None,
			NewLineOnAttributes = false,
			OmitXmlDeclaration = true,
			CloseOutput = false
		});
		writer.WriteStartDocument();
		writer.WriteStartElement("R");
		data = null;
		parameter = null;
		parameterIndex = -1;
		indexOfCollection = -1;
	}

	public override void SetStreamData(object[] inputData, IParameterCollection p)
	{
		data = inputData;
		parameter = p;
	}

	private bool PushCurrentValue()
	{
		if (parameterIndex == -1)
		{
			return false;
		}
		if (parameterIndex < ((IReadOnlyCollection<IParameter>)(object)parameter).Count)
		{
			if (indexOfCollection > -1)
			{
				IList list = (IList)data[parameterIndex];
				if (indexOfCollection < list.Count)
				{
					object o = list[indexOfCollection];
					xs.Serialize(writer, o);
					indexOfCollection++;
					return indexOfCollection < list.Count;
				}
				return false;
			}
			xs.Serialize(writer, data[parameterIndex]);
			return false;
		}
		return true;
	}

	protected override void CheckBuffer()
	{
		if (parameterIndex >= ((IReadOnlyCollection<IParameter>)(object)parameter).Count)
		{
			return;
		}
		while (!PushCurrentValue())
		{
			parameterIndex++;
			if (parameterIndex < ((IReadOnlyCollection<IParameter>)(object)parameter).Count)
			{
				IParameter val = ((IReadOnlyCollection<IParameter>)(object)parameter)[parameterIndex];
				ITypeDescriptor rootTypeDescriptor = val.GetRootTypeDescriptor();
				if (parameterIndex == ((IReadOnlyCollection<IParameter>)(object)parameter).Count - 1 && rootTypeDescriptor.IsCollection)
				{
					td = RuntimeHelper.Instance.GetFirstItem<ITypeDescriptor>((IEnumerable)rootTypeDescriptor.GetChildTypeDescriptors());
					indexOfCollection = 0;
				}
				else
				{
					td = rootTypeDescriptor;
					indexOfCollection = -1;
				}
				xs = new XmlSerializer(val.TypeReflector.GetDotNetType(td));
			}
			else
			{
				writer.WriteEndElement();
				writer.WriteEndDocument();
				writer.Flush();
				writer.Close();
			}
			if (parameterIndex != 0)
			{
				break;
			}
		}
	}
}
