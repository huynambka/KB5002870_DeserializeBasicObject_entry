using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Schema;

namespace Microsoft.SharePoint.Administration;

public static class SPSimpleUsageValidate
{
	internal const string DefaultKind = "Generic";

	internal const string DefaultSearchType = "Targeted";

	internal const string DefaultReplacementStrategy = "HashAndEncrypt";

	internal const string SchemaFileError = "Simple Usage Event Error: Schema file name {0} does not exist";

	internal const string DuplicateEventError = "Simple Usage Event Validation Error: Event {0} already exist";

	internal const string DuplicatePropertyError = "Simple Usage Event Validation Error: Duplicate Column Names {0}";

	internal const string TypeError = "Simple Usage Event Validation Error: Unsupported Type {0}";

	internal const string ScrubTypeError = "Simple Usage Event Validation Error: Invalid Scrub Kind {0}";

	internal const string SearchStrategyError = "Simple Usage Event Validation Error: Invalid Scrub Strategy {0}";

	internal const string PropertyNotDefinedError = "The name attribute is not defined in the schema";

	internal const string TypeNotDefinedError = "The type attribute is not defined in the schema";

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

	internal static Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> ValidateSimpleUsageEventSchema(string filePathName, string xsdPathName, Dictionary<string, List<SimpleUsagePropertySetting>> propertiesSetting, Dictionary<string, SimpleUsageEventData> eventData)
	{
		if (!File.Exists(filePathName))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Simple Usage Event Error: Schema file name {0} does not exist", new object[1] { filePathName }));
		}
		if (!File.Exists(xsdPathName))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Simple Usage Event Error: Schema file name {0} does not exist", new object[1] { xsdPathName }));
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
		XmlReader rdr = XmlReader.Create(new StringReader(xmlDocument.InnerXml), xmlReaderSettings);
		return BuildSchemaData(rdr, propertiesSetting, eventData);
	}

	internal static Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> BuildSchemaData(XmlReader rdr, Dictionary<string, List<SimpleUsagePropertySetting>> schemaScrubDefinition, Dictionary<string, SimpleUsageEventData> eventData)
	{
		Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> dictionary = new Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>>();
		string key = string.Empty;
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		string empty5 = string.Empty;
		string empty6 = string.Empty;
		string empty7 = string.Empty;
		int num = -1;
		int num2 = 1;
		using (rdr)
		{
			while (rdr.Read())
			{
				switch (rdr.Name)
				{
				case "event":
					if (rdr.IsStartElement())
					{
						key = rdr.GetAttribute("name");
						dictionary.Add(key, new Dictionary<string, SimpleUsagePropertySetting>());
						schemaScrubDefinition.Add(key, new List<SimpleUsagePropertySetting>());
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
							eventData.Add(key, new SimpleUsageEventData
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
						num2 = 1;
					}
					break;
				case "property":
					rdr.MoveToAttribute("name");
					empty = rdr.Value;
					rdr.MoveToAttribute("type");
					empty2 = rdr.Value;
					empty3 = string.Empty;
					empty4 = string.Empty;
					empty5 = string.Empty;
					empty6 = string.Empty;
					empty7 = string.Empty;
					num = -1;
					if (rdr.MoveToAttribute("scrubkind"))
					{
						empty3 = rdr.Value;
					}
					if (rdr.MoveToAttribute("scrubstrategy"))
					{
						empty4 = rdr.Value;
					}
					if (rdr.MoveToAttribute("replacementstrategy"))
					{
						empty5 = rdr.Value;
					}
					if (rdr.MoveToAttribute("enumname"))
					{
						empty6 = rdr.Value;
						if (!empty2.Equals("int", StringComparison.OrdinalIgnoreCase))
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Simple Usage Event Error: Schema file name {0} does not exist", new object[1] { empty6 }));
						}
						if (string.IsNullOrEmpty(empty6))
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Simple Usage Event Error: Schema file name {0} does not exist", new object[1] { empty6 }));
						}
						if (!rdr.MoveToAttribute("enumvalue"))
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "enum value is not defined"));
						}
						empty7 = rdr.Value;
						if (string.IsNullOrEmpty(empty7))
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Enum value is empty"));
						}
						string[] array = empty7.Split(',');
						num = array.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							if (string.IsNullOrEmpty(array[i].Trim()))
							{
								throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Enum value is invalid"));
							}
						}
					}
					if (string.IsNullOrEmpty(empty3) && (!string.IsNullOrEmpty(empty4) || !string.IsNullOrEmpty(empty5)))
					{
						empty3 = "Generic";
						empty4 = "Targeted";
						empty5 = "HashAndEncrypt";
					}
					else
					{
						if (!string.IsNullOrEmpty(empty3) && string.IsNullOrEmpty(empty4))
						{
							empty4 = "Targeted";
						}
						if (!string.IsNullOrEmpty(empty3) && string.IsNullOrEmpty(empty5))
						{
							empty5 = "HashAndEncrypt";
						}
					}
					dictionary[key].Add(empty, new SimpleUsagePropertySetting
					{
						PropertyType = empty2,
						EnumName = empty6,
						EnumValue = empty7,
						EnumMaxRange = num
					});
					if (!string.IsNullOrEmpty(empty3))
					{
						schemaScrubDefinition[key].Add(new SimpleUsagePropertySetting
						{
							ColumnIndex = (num2 + 4).ToString(CultureInfo.CurrentCulture),
							Kind = empty3,
							SearchStrategy = empty4,
							PropertyType = empty2,
							ReplacementStrategy = empty5
						});
					}
					num2++;
					break;
				}
			}
			return dictionary;
		}
	}
}
