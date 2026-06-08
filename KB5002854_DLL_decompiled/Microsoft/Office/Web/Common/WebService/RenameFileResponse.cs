using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.WebService;

public class RenameFileResponse : ARenameResponse, IWireDeserializable
{
	private const string KeyNewName = "NewName";

	private const string KeyDirectInvokeDavUrl = "DirectInvokeDavUrl";

	private const string KeyEditDocInClientUrl = "EditDocInClientUrl";

	private const string KeyOperationResult = "OperationResult";

	public string NewName { get; set; }

	public string DirectInvokeDavUrl { get; set; }

	public string EditDocInClientUrl { get; set; }

	public CommonOperationResult OperationResult { get; set; }

	public override int GetClassId()
	{
		return 1;
	}

	public override void Serialize(IWireSerializer serializer)
	{
		serializer.AddValue("NewName", NewName);
		serializer.AddValue("DirectInvokeDavUrl", DirectInvokeDavUrl);
		serializer.AddValue("EditDocInClientUrl", EditDocInClientUrl);
		serializer.AddValue("OperationResult", (int)OperationResult);
	}

	public void Deserialize(WireDeserializer deserializer)
	{
		using IEnumerator<string> enumerator = deserializer.GetKeys().GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch (enumerator.Current)
			{
			case "NewName":
				NewName = deserializer.GetString();
				break;
			case "DirectInvokeDavUrl":
				DirectInvokeDavUrl = deserializer.GetString();
				break;
			case "EditDocInClientUrl":
				EditDocInClientUrl = deserializer.GetString();
				break;
			case "OperationResult":
				OperationResult = (CommonOperationResult)deserializer.GetInt();
				break;
			}
		}
	}
}
