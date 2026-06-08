using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class Button : IBinarySerializable
{
	private string _id;

	internal string Id => _id;

	internal Button(EnhancedBinaryReader reader)
	{
		Deserialize(reader);
	}

	internal Button(string id)
	{
		_id = id;
	}

	internal abstract void Click(Document document, XPathNavigator container);

	internal abstract bool RequiresRoundTrip(Solution solution, out PostbackReason buttonPostbackReason);

	internal static Button CreateButton(KnownButtonTypes typeOfButton, EnhancedBinaryReader reader)
	{
		return typeOfButton switch
		{
			KnownButtonTypes.ButtonFormCode => new ButtonFormCode(reader), 
			KnownButtonTypes.ButtonNewRecord => new ButtonNewRecord(reader), 
			KnownButtonTypes.ButtonQuery => new ButtonQuery(reader), 
			KnownButtonTypes.ButtonRefresh => new ButtonRefresh(reader), 
			KnownButtonTypes.ButtonSubmit => new ButtonSubmit(reader), 
			KnownButtonTypes.ButtonUpdateForm => new ButtonUpdateForm(reader), 
			_ => throw new InfoPathException(), 
		};
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_id);
	}

	private void Deserialize(EnhancedBinaryReader reader)
	{
		_id = reader.ReadString();
	}

	internal abstract KnownButtonTypes GetButtonType();
}
