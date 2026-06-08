using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008F5 RID: 2293
	internal class SPGradualIndexPosition
	{
		// Token: 0x06005ED4 RID: 24276 RVA: 0x002D2940 File Offset: 0x002D0B40
		internal SPGradualIndexPosition()
		{
			this.Stage = SPGradualIndexWorkItemStage.None;
			this.ColName = string.Empty;
			this.Collation = 0;
			this.DeleteTransactionId = null;
			this.IsCurrent = false;
			this.ItemId = 0;
			this.CalculatedVersion = 0;
			this.Level = 0;
			this.RowsCompleted = 0;
		}

		// Token: 0x06005ED5 RID: 24277 RVA: 0x002D2998 File Offset: 0x002D0B98
		internal SPGradualIndexPosition(SPGradualIndexWorkItemStage stage, string columnName, string columnType, int collation, byte[] deleteTxId, bool isCurrent, int itemId, int calcVer, byte level, int rowsCompleted)
		{
			this.Stage = stage;
			this.ColName = columnName;
			this.ColType = columnType;
			this.Collation = collation;
			this.DeleteTransactionId = deleteTxId;
			this.IsCurrent = isCurrent;
			this.ItemId = itemId;
			this.CalculatedVersion = calcVer;
			this.Level = level;
			this.RowsCompleted = rowsCompleted;
		}

		// Token: 0x06005ED6 RID: 24278 RVA: 0x002D29F8 File Offset: 0x002D0BF8
		internal SPGradualIndexPosition(SPGradualIndexWorkItemStage stage, string columnName, int collation, int rowsCompleted)
		{
			this.Stage = stage;
			this.ColName = columnName;
			this.ColType = null;
			this.Collation = collation;
			this.DeleteTransactionId = null;
			this.IsCurrent = false;
			this.ItemId = 0;
			this.CalculatedVersion = 0;
			this.Level = 0;
			this.RowsCompleted = rowsCompleted;
		}

		// Token: 0x17001A99 RID: 6809
		// (get) Token: 0x06005ED7 RID: 24279 RVA: 0x002D2A52 File Offset: 0x002D0C52
		// (set) Token: 0x06005ED8 RID: 24280 RVA: 0x002D2A5A File Offset: 0x002D0C5A
		public SPGradualIndexWorkItemStage Stage { get; set; }

		// Token: 0x17001A9A RID: 6810
		// (get) Token: 0x06005ED9 RID: 24281 RVA: 0x002D2A63 File Offset: 0x002D0C63
		// (set) Token: 0x06005EDA RID: 24282 RVA: 0x002D2A6B File Offset: 0x002D0C6B
		public string ColName { get; set; }

		// Token: 0x17001A9B RID: 6811
		// (get) Token: 0x06005EDB RID: 24283 RVA: 0x002D2A74 File Offset: 0x002D0C74
		// (set) Token: 0x06005EDC RID: 24284 RVA: 0x002D2A7C File Offset: 0x002D0C7C
		public string ColType { get; set; }

		// Token: 0x17001A9C RID: 6812
		// (get) Token: 0x06005EDD RID: 24285 RVA: 0x002D2A85 File Offset: 0x002D0C85
		// (set) Token: 0x06005EDE RID: 24286 RVA: 0x002D2A8D File Offset: 0x002D0C8D
		public int Collation { get; set; }

		// Token: 0x17001A9D RID: 6813
		// (get) Token: 0x06005EDF RID: 24287 RVA: 0x002D2A96 File Offset: 0x002D0C96
		// (set) Token: 0x06005EE0 RID: 24288 RVA: 0x002D2A9E File Offset: 0x002D0C9E
		public byte[] DeleteTransactionId { get; set; }

		// Token: 0x17001A9E RID: 6814
		// (get) Token: 0x06005EE1 RID: 24289 RVA: 0x002D2AA7 File Offset: 0x002D0CA7
		// (set) Token: 0x06005EE2 RID: 24290 RVA: 0x002D2AAF File Offset: 0x002D0CAF
		public bool IsCurrent { get; set; }

		// Token: 0x17001A9F RID: 6815
		// (get) Token: 0x06005EE3 RID: 24291 RVA: 0x002D2AB8 File Offset: 0x002D0CB8
		// (set) Token: 0x06005EE4 RID: 24292 RVA: 0x002D2AC0 File Offset: 0x002D0CC0
		public int ItemId { get; set; }

		// Token: 0x17001AA0 RID: 6816
		// (get) Token: 0x06005EE5 RID: 24293 RVA: 0x002D2AC9 File Offset: 0x002D0CC9
		// (set) Token: 0x06005EE6 RID: 24294 RVA: 0x002D2AD1 File Offset: 0x002D0CD1
		public int CalculatedVersion { get; set; }

		// Token: 0x17001AA1 RID: 6817
		// (get) Token: 0x06005EE7 RID: 24295 RVA: 0x002D2ADA File Offset: 0x002D0CDA
		// (set) Token: 0x06005EE8 RID: 24296 RVA: 0x002D2AE2 File Offset: 0x002D0CE2
		public byte Level { get; set; }

		// Token: 0x17001AA2 RID: 6818
		// (get) Token: 0x06005EE9 RID: 24297 RVA: 0x002D2AEB File Offset: 0x002D0CEB
		// (set) Token: 0x06005EEA RID: 24298 RVA: 0x002D2AF3 File Offset: 0x002D0CF3
		public int RowsCompleted { get; set; }

		// Token: 0x06005EEB RID: 24299 RVA: 0x002D2AFC File Offset: 0x002D0CFC
		public string GetPayload(bool bAdding)
		{
			string text = "<GradualIndex Stage=\"" + this.Stage.ToString() + "\">";
			text += "<Collation>";
			text += this.Collation.ToString(CultureInfo.InvariantCulture);
			text += "</Collation>";
			if (bAdding)
			{
				string text2 = this.ColName;
				if (!string.IsNullOrEmpty(text2))
				{
					if (text2.StartsWith("tp_", StringComparison.OrdinalIgnoreCase))
					{
						text2 = text2 + "," + this.ColType;
					}
					text = text + "<ColName>" + text2 + "</ColName>";
				}
				if (this.Stage == SPGradualIndexWorkItemStage.Processing)
				{
					string text3;
					if (this.DeleteTransactionId == null)
					{
						text3 = "0x";
					}
					else
					{
						text3 = SPUtility.HexStringFromBytes(this.DeleteTransactionId);
					}
					text += "<DeleteTransactionId>";
					text += text3;
					text += "</DeleteTransactionId>";
					text += "<IsCurrent>";
					text += Convert.ToInt32(this.IsCurrent).ToString(CultureInfo.InvariantCulture);
					text += "</IsCurrent>";
					text += "<ItemId>";
					text += this.ItemId.ToString(CultureInfo.InvariantCulture);
					text += "</ItemId>";
					text += "<CalculatedVersion>";
					text += this.CalculatedVersion.ToString(CultureInfo.InvariantCulture);
					text += "</CalculatedVersion>";
					text += "<Level>";
					text += this.Level.ToString(CultureInfo.InvariantCulture);
					text += "</Level>";
				}
			}
			text += "<RowsCompleted>";
			text += this.RowsCompleted.ToString(CultureInfo.InvariantCulture);
			text += "</RowsCompleted>";
			return text + "</GradualIndex>";
		}

		// Token: 0x06005EEC RID: 24300 RVA: 0x002D2CFC File Offset: 0x002D0EFC
		internal static string GetStartingPayload(SPWeb web, SPField field, bool bAdding)
		{
			string text = "<GradualIndex Stage=\"" + SPGradualIndexWorkItemStage.Starting.ToString() + "\">";
			if (bAdding)
			{
				string text2 = field.ColName;
				if (text2.StartsWith("tp_", StringComparison.OrdinalIgnoreCase))
				{
					string text3 = SPGradualIndexPosition.s_dictTpColTypes[text2];
					text2 = text2 + "," + text3;
				}
				text = text + "<ColName>" + text2 + "</ColName>";
			}
			int num = (int)(field.NeedsCollation ? web.RegionalSettings.Collation : 0);
			text += "<Collation>";
			text += num.ToString(CultureInfo.InvariantCulture);
			text += "</Collation>";
			text += "<RowsCompleted>0</RowsCompleted>";
			return text + "</GradualIndex>";
		}

		// Token: 0x06005EED RID: 24301 RVA: 0x002D2DC4 File Offset: 0x002D0FC4
		public static SPGradualIndexPosition ParseFromPayload(string strPayload)
		{
			string empty = string.Empty;
			string text = null;
			int num = 0;
			byte[] array = null;
			bool flag = false;
			int num2 = 0;
			int num3 = 0;
			byte b = 0;
			int num4 = 0;
			StringReader stringReader = new StringReader(strPayload);
			XmlReader xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Prohibit
			});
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
			SPGradualIndexWorkItemStage spgradualIndexWorkItemStage = (SPGradualIndexWorkItemStage)Enum.Parse(typeof(SPGradualIndexWorkItemStage), attribute);
			if (!xmlReader.Read())
			{
				throw new ArgumentException("Unexpected error reading GradualIndex details", "strPayload");
			}
			bool flag2 = true;
			while (flag2)
			{
				if (xmlReader.NodeType == XmlNodeType.EndElement)
				{
					if (xmlReader.Name != "GradualIndex")
					{
						throw new ArgumentException("Unexpected EndElement reached when reading GradualIndex details", "strPayload");
					}
					break;
				}
				else
				{
					if (xmlReader.NodeType != XmlNodeType.Element)
					{
						throw new ArgumentException("Unexpected node reached when reading GradualIndex details", "strPayload");
					}
					string name = xmlReader.Name;
					string text2 = xmlReader.ReadElementContentAsString();
					string text3;
					switch (text3 = name)
					{
					case "ColName":
						flag2 = SPGradualIndexPosition.ValidateColName(text2, out empty, out text);
						if (!flag2)
						{
							SPGradualIndexPosition.ThrowInvalidElementException("ColName", text2);
							continue;
						}
						continue;
					case "Collation":
					{
						int num6;
						flag2 = int.TryParse(text2, out num6);
						if (!flag2)
						{
							SPGradualIndexPosition.ThrowInvalidElementException("Collation", text2);
						}
						num = num6;
						continue;
					}
					case "DeleteTransactionId":
						if (text2 == "0x")
						{
							array = null;
							continue;
						}
						array = SPUtility.HexStringToByteArray(text2);
						continue;
					case "IsCurrent":
					{
						int num6;
						flag2 = int.TryParse(text2, out num6);
						if (!flag2 || (num6 != 0 && num6 != 1))
						{
							SPGradualIndexPosition.ThrowInvalidElementException("IsCurrent", text2);
						}
						flag = num6 == 1;
						continue;
					}
					case "ItemId":
					{
						int num6;
						flag2 = int.TryParse(text2, out num6);
						if (!flag2)
						{
							SPGradualIndexPosition.ThrowInvalidElementException("ItemId", text2);
						}
						num2 = num6;
						continue;
					}
					case "CalculatedVersion":
					{
						int num6;
						flag2 = int.TryParse(text2, out num6);
						if (!flag2)
						{
							SPGradualIndexPosition.ThrowInvalidElementException("CalculatedVersion", text2);
						}
						num3 = num6;
						continue;
					}
					case "Level":
					{
						byte b2;
						flag2 = byte.TryParse(text2, out b2);
						if (!flag2)
						{
							SPGradualIndexPosition.ThrowInvalidElementException("Level", text2);
						}
						b = b2;
						continue;
					}
					case "RowsCompleted":
					{
						int num6;
						flag2 = int.TryParse(text2, out num6);
						if (!flag2)
						{
							SPGradualIndexPosition.ThrowInvalidElementException("RowsCompleted", text2);
						}
						num4 = num6;
						continue;
					}
					}
					throw new ArgumentException("Unexpected Element reached when reading GradualIndex details", "strPayload");
				}
			}
			return new SPGradualIndexPosition(spgradualIndexWorkItemStage, empty, text, num, array, flag, num2, num3, b, num4);
		}

		// Token: 0x06005EEE RID: 24302 RVA: 0x002D3110 File Offset: 0x002D1310
		private static void ThrowInvalidElementException(string strElement, string strContent)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0} element contains an invalid value '{1}'", new object[] { strElement, strContent });
			throw new ArgumentException(text);
		}

		// Token: 0x06005EEF RID: 24303 RVA: 0x002D3144 File Offset: 0x002D1344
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
				int num2 = strContent.IndexOfAny(SPGradualIndexPosition.s_rgNums);
				if (num2 <= 0)
				{
					return false;
				}
				strColType = strContent.Substring(0, num2);
				if (0 > Array.BinarySearch<string>(SPGradualIndexPosition.s_rgColTypes, strColType))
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

		// Token: 0x04003931 RID: 14641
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

		// Token: 0x04003932 RID: 14642
		private static char[] s_rgNums = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

		// Token: 0x04003933 RID: 14643
		private static string[] s_rgColTypes = new string[] { "bit", "datetime", "float", "int", "ntext", "nvarchar", "sql_variant", "uniqueIdentifier" };
	}
}
