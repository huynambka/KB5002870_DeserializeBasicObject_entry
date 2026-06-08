using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class VGSDataBinding : VGSXmlParser
{
	public const string AttributeName = "Name";

	public const string ValField = "Value";

	private static string[] dataTypeNames = new string[5] { "BindingConnections", "BindingConnection", "Binding", "PrimaryKeys", "PrimaryKey" };

	private static string[] connectionFields = new string[1] { "RecordsetID" };

	private static string[] bindingFields = new string[2] { "BindingID", "Row" };

	private List<Connection> bindingConnections = new List<Connection>();

	private Connection currentConnection;

	private Binding currentBinding;

	private string currentPrimaryKey;

	private string currentComplexDataName;

	public static string[] DataTypeNames => dataTypeNames;

	public static string[] ConnectionFields => connectionFields;

	public static string[] BindingFields => bindingFields;

	public List<Connection> BindingConnections => bindingConnections;

	protected override void SetCurrentComplexDataName(string complexDataName)
	{
		if (complexDataName == DataTypeNames[0])
		{
			currentComplexDataName = DataTypeNames[0];
		}
		else if (complexDataName == DataTypeNames[1])
		{
			currentConnection = new Connection();
			BindingConnections.Add(currentConnection);
			currentComplexDataName = DataTypeNames[1];
		}
		else if (complexDataName == DataTypeNames[2])
		{
			currentBinding = new Binding();
			currentConnection.Bindings.Add(currentBinding);
			currentComplexDataName = DataTypeNames[2];
		}
		else if (complexDataName == DataTypeNames[4])
		{
			currentComplexDataName = DataTypeNames[4];
		}
	}

	protected override void SetAttributeValue(string attributeName, string attributeValue)
	{
		if (currentComplexDataName == DataTypeNames[1])
		{
			if (attributeName == ConnectionFields[0])
			{
				currentConnection.RecordsetID = attributeValue;
			}
		}
		else if (currentComplexDataName == DataTypeNames[2])
		{
			if (attributeName == BindingFields[0])
			{
				currentBinding.BindingID = attributeValue;
			}
			else if (attributeName == BindingFields[1])
			{
				currentBinding.Row = attributeValue;
			}
		}
		else if (currentComplexDataName == DataTypeNames[4] && attributeName == "Value")
		{
			currentPrimaryKey = attributeValue;
			currentBinding.PrimaryKeys.Add(currentPrimaryKey);
		}
	}

	protected override void SetElementValue(string elementName, string elementValue)
	{
	}
}
