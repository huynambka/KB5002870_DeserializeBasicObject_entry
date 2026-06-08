using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Buttons : Dictionary<string, Button>
{
	internal KnownButtonTypes CreateAndAddNewButton(string buttonId, XslElement buttonElement, Solution solution)
	{
		string text = string.Empty;
		XslAttribute attribute = buttonElement.GetAttribute("action", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			text = attribute.GetValue();
		}
		Button button = null;
		switch (text)
		{
		case "":
			button = new ButtonFormCode(buttonId);
			break;
		case "query":
			button = new ButtonQuery(buttonId);
			break;
		case "submit":
			button = new ButtonSubmit(buttonId);
			break;
		case "refresh":
			button = new ButtonRefresh(buttonId, buttonElement);
			break;
		case "new":
			button = new ButtonNewRecord(buttonId);
			break;
		case "updateForm":
			button = new ButtonUpdateForm(buttonId);
			break;
		default:
			solution.ConverterLog.Add(ConverterLogId.ConverterControlButtonUnsupportedXDAction, buttonElement.LogLocation, buttonId);
			return KnownButtonTypes.ButtonUnknown;
		}
		if (ContainsKey(buttonId))
		{
			solution.ConverterLog.Add(ConverterLogId.ConverterControlButtonDuplicateIdIgnore, ConverterLogLocation.Create(buttonId, buttonElement.LogLocation.FileName, buttonElement.LogLocation.LineNumber, buttonElement.LogLocation.LinePosition));
		}
		else
		{
			Add(buttonId, button);
		}
		return button.GetButtonType();
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(base.Count);
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, Button> current = enumerator.Current;
			KnownButtonTypes buttonType = current.Value.GetButtonType();
			writer.Write(current.Key);
			writer.Write((int)buttonType);
			current.Value.Serialize(writer);
		}
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			string key = reader.ReadString();
			KnownButtonTypes typeOfButton = (KnownButtonTypes)reader.ReadInt32();
			Button value = Button.CreateButton(typeOfButton, reader);
			Add(key, value);
		}
	}
}
