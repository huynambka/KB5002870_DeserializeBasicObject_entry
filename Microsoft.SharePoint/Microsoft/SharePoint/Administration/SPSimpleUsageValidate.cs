using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Schema;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BA2 RID: 2978
	public static class SPSimpleUsageValidate
	{
		// Token: 0x06007E54 RID: 32340 RVA: 0x0039A094 File Offset: 0x00398294
		internal static Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> ValidateSimpleUsageEventSchema(string filePathName, string xsdPathName, Dictionary<string, List<SimpleUsagePropertySetting>> propertiesSetting, Dictionary<string, SimpleUsageEventData> eventData)
		{
			if (!File.Exists(filePathName))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Simple Usage Event Error: Schema file name {0} does not exist", new object[] { filePathName }));
			}
			if (!File.Exists(xsdPathName))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Simple Usage Event Error: Schema file name {0} does not exist", new object[] { xsdPathName }));
			}
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.Schemas.Add("urn:Microsoft.SharePoint.Administration", xsdPathName);
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.ValidationFlags |= XmlSchemaValidationFlags.ProcessInlineSchema;
			xmlReaderSettings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
			xmlReaderSettings.XmlResolver = null;
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			xmlReaderSettings.MaxCharactersFromEntities = 1048576L;
			xmlReaderSettings.MaxCharactersInDocument = 1048576L;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(filePathName);
			XmlReader xmlReader = XmlReader.Create(new StringReader(xmlDocument.InnerXml), xmlReaderSettings);
			return SPSimpleUsageValidate.BuildSchemaData(xmlReader, propertiesSetting, eventData);
		}

		// Token: 0x06007E55 RID: 32341 RVA: 0x0039A180 File Offset: 0x00398380
		internal static Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> BuildSchemaData(XmlReader rdr, Dictionary<string, List<SimpleUsagePropertySetting>> schemaScrubDefinition, Dictionary<string, SimpleUsageEventData> eventData)
		{
			Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> dictionary = new Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>>();
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			string text6 = string.Empty;
			string text7 = string.Empty;
			string text8 = string.Empty;
			int num = 1;
			try
			{
				while (rdr.Read())
				{
					string name;
					if ((name = rdr.Name) != null)
					{
						if (!(name == "event"))
						{
							if (name == "property")
							{
								rdr.MoveToAttribute("name");
								text2 = rdr.Value;
								rdr.MoveToAttribute("type");
								text3 = rdr.Value;
								text4 = string.Empty;
								text5 = string.Empty;
								text6 = string.Empty;
								text7 = string.Empty;
								text8 = string.Empty;
								int num2 = -1;
								if (rdr.MoveToAttribute("scrubkind"))
								{
									text4 = rdr.Value;
								}
								if (rdr.MoveToAttribute("scrubstrategy"))
								{
									text5 = rdr.Value;
								}
								if (rdr.MoveToAttribute("replacementstrategy"))
								{
									text6 = rdr.Value;
								}
								if (rdr.MoveToAttribute("enumname"))
								{
									text7 = rdr.Value;
									if (!text3.Equals("int", StringComparison.OrdinalIgnoreCase))
									{
										throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Simple Usage Event Error: Schema file name {0} does not exist", new object[] { text7 }));
									}
									if (string.IsNullOrEmpty(text7))
									{
										throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Simple Usage Event Error: Schema file name {0} does not exist", new object[] { text7 }));
									}
									if (!rdr.MoveToAttribute("enumvalue"))
									{
										throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "enum value is not defined", new object[0]));
									}
									text8 = rdr.Value;
									if (string.IsNullOrEmpty(text8))
									{
										throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Enum value is empty", new object[0]));
									}
									string[] array = text8.Split(new char[] { ',' });
									num2 = array.Length - 1;
									for (int i = 0; i <= num2; i++)
									{
										if (string.IsNullOrEmpty(array[i].Trim()))
										{
											throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Enum value is invalid", new object[0]));
										}
									}
								}
								if (string.IsNullOrEmpty(text4) && (!string.IsNullOrEmpty(text5) || !string.IsNullOrEmpty(text6)))
								{
									text4 = "Generic";
									text5 = "Targeted";
									text6 = "HashAndEncrypt";
								}
								else
								{
									if (!string.IsNullOrEmpty(text4) && string.IsNullOrEmpty(text5))
									{
										text5 = "Targeted";
									}
									if (!string.IsNullOrEmpty(text4) && string.IsNullOrEmpty(text6))
									{
										text6 = "HashAndEncrypt";
									}
								}
								dictionary[text].Add(text2, new SimpleUsagePropertySetting
								{
									PropertyType = text3,
									EnumName = text7,
									EnumValue = text8,
									EnumMaxRange = num2
								});
								if (!string.IsNullOrEmpty(text4))
								{
									schemaScrubDefinition[text].Add(new SimpleUsagePropertySetting
									{
										ColumnIndex = (num + 4).ToString(CultureInfo.CurrentCulture),
										Kind = text4,
										SearchStrategy = text5,
										PropertyType = text3,
										ReplacementStrategy = text6
									});
								}
								num++;
							}
						}
						else if (rdr.IsStartElement())
						{
							text = rdr.GetAttribute("name");
							dictionary.Add(text, new Dictionary<string, SimpleUsagePropertySetting>());
							schemaScrubDefinition.Add(text, new List<SimpleUsagePropertySetting>());
							string attribute = rdr.GetAttribute("isclientgenerated");
							string attribute2 = rdr.GetAttribute("onprem");
							string attribute3 = rdr.GetAttribute("noexporttocosmos");
							string attribute4 = rdr.GetAttribute("uploaderTier");
							string attribute5 = rdr.GetAttribute("dataTransformer");
							string attribute6 = rdr.GetAttribute("ispublic");
							string attribute7 = rdr.GetAttribute("ToUsageDB");
							string attribute8 = rdr.GetAttribute("ToCIL");
							string attribute9 = rdr.GetAttribute("hourlyReport");
							if (!string.IsNullOrEmpty(attribute) || !string.IsNullOrEmpty(attribute2) || !string.IsNullOrEmpty(attribute3) || !string.IsNullOrEmpty(attribute4) || !string.IsNullOrEmpty(attribute6))
							{
								eventData.Add(text, new SimpleUsageEventData
								{
									IsClientGenerated = (!string.IsNullOrEmpty(attribute) && bool.Parse(attribute)),
									OnPrem = (!string.IsNullOrEmpty(attribute2) && bool.Parse(attribute2)),
									NoExportToCosmos = (!string.IsNullOrEmpty(attribute3) && bool.Parse(attribute3)),
									UploaderTier = (string.IsNullOrEmpty(attribute4) ? string.Empty : attribute4),
									IsPublic = (!string.IsNullOrEmpty(attribute6) && bool.Parse(attribute6)),
									ToUsageDB = (!string.IsNullOrEmpty(attribute7) && bool.Parse(attribute7)),
									ToCIL = (!string.IsNullOrEmpty(attribute8) && bool.Parse(attribute8)),
									DataTransformer = (string.IsNullOrEmpty(attribute5) ? string.Empty : attribute5),
									HourlyReport = (!string.IsNullOrEmpty(attribute9) && bool.Parse(attribute9))
								});
							}
							num = 1;
						}
					}
				}
			}
			finally
			{
				if (rdr != null)
				{
					((IDisposable)rdr).Dispose();
				}
			}
			return dictionary;
		}

		// Token: 0x0400471E RID: 18206
		internal const string DefaultKind = "Generic";

		// Token: 0x0400471F RID: 18207
		internal const string DefaultSearchType = "Targeted";

		// Token: 0x04004720 RID: 18208
		internal const string DefaultReplacementStrategy = "HashAndEncrypt";

		// Token: 0x04004721 RID: 18209
		internal const string SchemaFileError = "Simple Usage Event Error: Schema file name {0} does not exist";

		// Token: 0x04004722 RID: 18210
		internal const string DuplicateEventError = "Simple Usage Event Validation Error: Event {0} already exist";

		// Token: 0x04004723 RID: 18211
		internal const string DuplicatePropertyError = "Simple Usage Event Validation Error: Duplicate Column Names {0}";

		// Token: 0x04004724 RID: 18212
		internal const string TypeError = "Simple Usage Event Validation Error: Unsupported Type {0}";

		// Token: 0x04004725 RID: 18213
		internal const string ScrubTypeError = "Simple Usage Event Validation Error: Invalid Scrub Kind {0}";

		// Token: 0x04004726 RID: 18214
		internal const string SearchStrategyError = "Simple Usage Event Validation Error: Invalid Scrub Strategy {0}";

		// Token: 0x04004727 RID: 18215
		internal const string PropertyNotDefinedError = "The name attribute is not defined in the schema";

		// Token: 0x04004728 RID: 18216
		internal const string TypeNotDefinedError = "The type attribute is not defined in the schema";

		// Token: 0x04004729 RID: 18217
		internal static Dictionary<string, SqlDbType> SupportedTypes = new Dictionary<string, SqlDbType>
		{
			{
				"int",
				SqlDbType.Int
			},
			{
				"double",
				SqlDbType.Float
			},
			{
				"bool",
				SqlDbType.Bit
			},
			{
				"string",
				SqlDbType.VarChar
			},
			{
				"DateTime",
				SqlDbType.DateTime
			},
			{
				"Guid",
				SqlDbType.UniqueIdentifier
			},
			{
				"long",
				SqlDbType.BigInt
			}
		};
	}
}
