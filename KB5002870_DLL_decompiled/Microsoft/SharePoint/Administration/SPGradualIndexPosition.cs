using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPGradualIndexPosition
{
	private static Dictionary<string, string> s_dictTpColTypes = new Dictionary<string, string>
	{
		{ "tp_Author", "int" },
		{ "tp_CheckoutUserId", "int" },
		{ "tp_ContentTypeId", "varbinary(512)" },
		{ "tp_CopySource", "nvarchar(260)" },
		{ "tp_Created", "datetime" },
		{ "tp_Editor", "int" },
		{ "tp_GUID", "uniqueidentifier" },
		{ "tp_InstanceID", "int" },
		{ "tp_IsCurrentVersion", "bit" },
		{ "tp_ItemOrder", "float" },
		{ "tp_Level", "int" },
		{ "tp_Modified", "datetime" },
		{ "tp_Version", "int" },
		{ "tp_WorkflowInstanceID", "uniqueidentifier" },
		{ "tp_WorkflowVersion", "int" }
	};

	private static char[] s_rgNums = new char[10] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

	private static string[] s_rgColTypes = new string[8] { "bit", "datetime", "float", "int", "ntext", "nvarchar", "sql_variant", "uniqueIdentifier" };

	public SPGradualIndexWorkItemStage Stage { get; set; }

	public string ColName { get; set; }

	public string ColType { get; set; }

	public int Collation { get; set; }

	public byte[] DeleteTransactionId { get; set; }

	public bool IsCurrent { get; set; }

	public int ItemId { get; set; }

	public int CalculatedVersion { get; set; }

	public byte Level { get; set; }

	public int RowsCompleted { get; set; }

	internal SPGradualIndexPosition()
	{
		Stage = SPGradualIndexWorkItemStage.None;
		ColName = string.Empty;
		Collation = 0;
		DeleteTransactionId = null;
		IsCurrent = false;
		ItemId = 0;
		CalculatedVersion = 0;
		Level = 0;
		RowsCompleted = 0;
	}

	internal SPGradualIndexPosition(SPGradualIndexWorkItemStage stage, string columnName, string columnType, int collation, byte[] deleteTxId, bool isCurrent, int itemId, int calcVer, byte level, int rowsCompleted)
	{
		Stage = stage;
		ColName = columnName;
		ColType = columnType;
		Collation = collation;
		DeleteTransactionId = deleteTxId;
		IsCurrent = isCurrent;
		ItemId = itemId;
		CalculatedVersion = calcVer;
		Level = level;
		RowsCompleted = rowsCompleted;
	}

	internal SPGradualIndexPosition(SPGradualIndexWorkItemStage stage, string columnName, int collation, int rowsCompleted)
	{
		Stage = stage;
		ColName = columnName;
		ColType = null;
		Collation = collation;
		DeleteTransactionId = null;
		IsCurrent = false;
		ItemId = 0;
		CalculatedVersion = 0;
		Level = 0;
		RowsCompleted = rowsCompleted;
	}

	public string GetPayload(bool bAdding)
	{
		string text = "<GradualIndex Stage=\"" + Stage.ToString() + "\">";
		text += "<Collation>";
		text += Collation.ToString(CultureInfo.InvariantCulture);
		text += "</Collation>";
		if (bAdding)
		{
			string text2 = ColName;
			if (!string.IsNullOrEmpty(text2))
			{
				if (text2.StartsWith("tp_", StringComparison.OrdinalIgnoreCase))
				{
					text2 = text2 + "," + ColType;
				}
				text = text + "<ColName>" + text2 + "</ColName>";
			}
			if (Stage == SPGradualIndexWorkItemStage.Processing)
			{
				string text3 = ((DeleteTransactionId != null) ? SPUtility.HexStringFromBytes(DeleteTransactionId) : "0x");
				text += "<DeleteTransactionId>";
				text += text3;
				text += "</DeleteTransactionId>";
				text += "<IsCurrent>";
				text += Convert.ToInt32(IsCurrent).ToString(CultureInfo.InvariantCulture);
				text += "</IsCurrent>";
				text += "<ItemId>";
				text += ItemId.ToString(CultureInfo.InvariantCulture);
				text += "</ItemId>";
				text += "<CalculatedVersion>";
				text += CalculatedVersion.ToString(CultureInfo.InvariantCulture);
				text += "</CalculatedVersion>";
				text += "<Level>";
				text += Level.ToString(CultureInfo.InvariantCulture);
				text += "</Level>";
			}
		}
		text += "<RowsCompleted>";
		text += RowsCompleted.ToString(CultureInfo.InvariantCulture);
		text += "</RowsCompleted>";
		return text + "</GradualIndex>";
	}

	internal static string GetStartingPayload(SPWeb web, SPField field, bool bAdding)
	{
		string text = "<GradualIndex Stage=\"" + SPGradualIndexWorkItemStage.Starting.ToString() + "\">";
		if (bAdding)
		{
			string text2 = field.ColName;
			if (text2.StartsWith("tp_", StringComparison.OrdinalIgnoreCase))
			{
				string text3 = s_dictTpColTypes[text2];
				text2 = text2 + "," + text3;
			}
			text = text + "<ColName>" + text2 + "</ColName>";
		}
		int num = (field.NeedsCollation ? web.RegionalSettings.Collation : 0);
		text += "<Collation>";
		text += num.ToString(CultureInfo.InvariantCulture);
		text += "</Collation>";
		text += "<RowsCompleted>0</RowsCompleted>";
		return text + "</GradualIndex>";
	}

	public static SPGradualIndexPosition ParseFromPayload(string strPayload)
	{
		SPGradualIndexWorkItemStage sPGradualIndexWorkItemStage = SPGradualIndexWorkItemStage.None;
		string strColName = string.Empty;
		string strColType = null;
		int collation = 0;
		byte[] deleteTxId = null;
		bool isCurrent = false;
		int itemId = 0;
		int calcVer = 0;
		byte level = 0;
		int rowsCompleted = 0;
		StringReader input = new StringReader(strPayload);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
		XmlNodeType xmlNodeType = xmlReader.MoveToContent();
		if (xmlNodeType != XmlNodeType.Element || xmlReader.Name != "GradualIndex")
		{
			throw new ArgumentException("Root element of payload should be <GradualIndex>", "strPayload");
		}
		string attribute = xmlReader.GetAttribute("Stage");
		if (string.IsNullOrEmpty(attribute))
		{
			throw new ArgumentException("GradualIndex element is missing required attribute Stage", "strPayload");
		}
		sPGradualIndexWorkItemStage = (SPGradualIndexWorkItemStage)Enum.Parse(typeof(SPGradualIndexWorkItemStage), attribute);
		if (!xmlReader.Read())
		{
			throw new ArgumentException("Unexpected error reading GradualIndex details", "strPayload");
		}
		bool flag = true;
		while (flag)
		{
			if (xmlReader.NodeType == XmlNodeType.EndElement)
			{
				if (!(xmlReader.Name != "GradualIndex"))
				{
					break;
				}
				throw new ArgumentException("Unexpected EndElement reached when reading GradualIndex details", "strPayload");
			}
			if (xmlReader.NodeType != XmlNodeType.Element)
			{
				throw new ArgumentException("Unexpected node reached when reading GradualIndex details", "strPayload");
			}
			string name = xmlReader.Name;
			string text = xmlReader.ReadElementContentAsString();
			int result;
			switch (name)
			{
			case "ColName":
				flag = ValidateColName(text, out strColName, out strColType);
				if (!flag)
				{
					ThrowInvalidElementException("ColName", text);
				}
				break;
			case "Collation":
				flag = int.TryParse(text, out result);
				if (!flag)
				{
					ThrowInvalidElementException("Collation", text);
				}
				collation = result;
				break;
			case "DeleteTransactionId":
				deleteTxId = ((!(text == "0x")) ? SPUtility.HexStringToByteArray(text) : null);
				break;
			case "IsCurrent":
				flag = int.TryParse(text, out result);
				if (!flag || (result != 0 && result != 1))
				{
					ThrowInvalidElementException("IsCurrent", text);
				}
				isCurrent = result == 1;
				break;
			case "ItemId":
				flag = int.TryParse(text, out result);
				if (!flag)
				{
					ThrowInvalidElementException("ItemId", text);
				}
				itemId = result;
				break;
			case "CalculatedVersion":
				flag = int.TryParse(text, out result);
				if (!flag)
				{
					ThrowInvalidElementException("CalculatedVersion", text);
				}
				calcVer = result;
				break;
			case "Level":
			{
				flag = byte.TryParse(text, out var result2);
				if (!flag)
				{
					ThrowInvalidElementException("Level", text);
				}
				level = result2;
				break;
			}
			case "RowsCompleted":
				flag = int.TryParse(text, out result);
				if (!flag)
				{
					ThrowInvalidElementException("RowsCompleted", text);
				}
				rowsCompleted = result;
				break;
			default:
				throw new ArgumentException("Unexpected Element reached when reading GradualIndex details", "strPayload");
			}
		}
		return new SPGradualIndexPosition(sPGradualIndexWorkItemStage, strColName, strColType, collation, deleteTxId, isCurrent, itemId, calcVer, level, rowsCompleted);
	}

	private static void ThrowInvalidElementException(string strElement, string strContent)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "{0} element contains an invalid value '{1}'", new object[2] { strElement, strContent });
		throw new ArgumentException(message);
	}

	private static bool ValidateColName(string strContent, out string strColName, out string strColType)
	{
		strColName = string.Empty;
		strColType = null;
		if (strContent.StartsWith("tp_", StringComparison.OrdinalIgnoreCase))
		{
			int num = strContent.IndexOf(',');
			if (num < 0 || num == strContent.Length - 1)
			{
				return false;
			}
			strColName = strContent.Substring(0, num);
			strColType = strContent.Substring(num + 1);
		}
		else
		{
			int num2 = strContent.IndexOfAny(s_rgNums);
			if (num2 <= 0)
			{
				return false;
			}
			strColType = strContent.Substring(0, num2);
			if (0 > Array.BinarySearch(s_rgColTypes, strColType))
			{
				return false;
			}
			if (strColType == "nvarchar")
			{
				strColType = "nvarchar(max)";
			}
			for (int i = num2; i < strContent.Length; i++)
			{
				if (!char.IsNumber(strContent, i))
				{
					return false;
				}
			}
			strColName = strContent;
		}
		return true;
	}
}
