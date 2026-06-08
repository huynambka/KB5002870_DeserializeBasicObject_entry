using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class ResourceSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
		SPImportSettings settings = null;
		if (importStreamingContext != null)
		{
			settings = importStreamingContext.Settings;
		}
		XmlElement xmlElement = (XmlElement)info.GetValue("Resource", typeof(XmlElement));
		SPUserResourceCollection userResourceCollection = GetUserResourceCollection(xmlElement, obj, settings);
		if (userResourceCollection != null)
		{
			SPUserResource sPUserResource = userResourceCollection[xmlElement.GetAttribute("Name")];
			if (sPUserResource == null)
			{
				AddUserResource(userResourceCollection, xmlElement, settings);
			}
			else
			{
				UpdateUserResource(sPUserResource, xmlElement, settings);
			}
		}
		return null;
	}

	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (context.Context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (obj is DataRow)
		{
			GetDataFromDataSet(obj, info, context);
			return;
		}
		if (obj is SPUserResource)
		{
			GetDataFromObjectModel(obj, info, context);
			return;
		}
		throw new InvalidOperationException();
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		DataRow dataRow = (DataRow)obj;
		DataRow[] childRows = dataRow.GetChildRows("AllResourcesRelation");
		if (childRows.Length <= 0)
		{
			return;
		}
		info.AddValue("Name", dataRow.ItemArray[1]);
		int num = (((bool)dataRow.ItemArray[2]) ? 1 : 0);
		info.AddValue("Type", num);
		StringBuilder stringBuilder = new StringBuilder();
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		DataRow[] array = childRows;
		foreach (DataRow dataRow2 in array)
		{
			xmlTextWriter.WriteStartElement("Data");
			xmlTextWriter.WriteAttributeString("Language", dataRow2.ItemArray[3].ToString());
			xmlTextWriter.WriteAttributeString("Dirty", ((bool)dataRow2.ItemArray[2]) ? "1" : "0");
			if (num == 0)
			{
				xmlTextWriter.WriteAttributeString("Value", dataRow2.ItemArray[4].ToString());
			}
			else
			{
				xmlTextWriter.WriteAttributeString("Value", dataRow2.ItemArray[5].ToString());
			}
			xmlTextWriter.WriteEndElement();
		}
		info.AddValue("Data", new XmlString(stringBuilder.ToString(), XmlStringType.Element), typeof(XmlString));
	}

	protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
	{
		SPUserResource sPUserResource = (SPUserResource)obj;
		info.AddValue("Name", sPUserResource.Name);
		info.AddValue("Type", ((int)sPUserResource.Type).ToString());
		StringBuilder stringBuilder = new StringBuilder();
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		foreach (KeyValuePair<int, SPUserResourceValue> item in sPUserResource.ValueDict)
		{
			xmlTextWriter.WriteStartElement("Data");
			xmlTextWriter.WriteAttributeString("Language", item.Key.ToString());
			xmlTextWriter.WriteAttributeString("Dirty", item.Value.Dirty ? "1" : "0");
			xmlTextWriter.WriteAttributeString("Value", item.Value.Value);
			xmlTextWriter.WriteEndElement();
		}
		info.AddValue("Data", new XmlString(stringBuilder.ToString(), XmlStringType.Element), typeof(XmlString));
	}

	private SPUserResourceCollection GetUserResourceCollection(XmlElement resourcesData, object obj, SPImportSettings settings)
	{
		SPUserResourceCollection sPUserResourceCollection = null;
		if (obj is SPList sPList)
		{
			sPUserResourceCollection = sPList.UserResources;
		}
		else if (obj is SPWeb sPWeb)
		{
			sPUserResourceCollection = sPWeb.UserResources;
		}
		if (sPUserResourceCollection == null)
		{
			string attribute = resourcesData.GetAttribute("Name");
			string text = "Invalid object for Resources";
			SPImportObject sPImportObject = new SPImportObject();
			sPImportObject.SourceUrl = attribute;
			settings.Logger.Log(DeploymentLogSeverity.Error, sPImportObject, text);
			if (settings.HaltOnNonfatalError)
			{
				throw new SPException(text);
			}
		}
		return sPUserResourceCollection;
	}

	private void AddUserResource(SPUserResourceCollection userResources, XmlElement resourceData, SPImportSettings settings)
	{
		SPUserResource sPUserResource = null;
		if (!resourceData.HasChildNodes)
		{
			return;
		}
		string attribute = resourceData.GetAttribute("Name");
		SPResourceType type = (SPResourceType)int.Parse(resourceData.GetAttribute("Type"), NumberStyles.None, CultureInfo.InvariantCulture);
		sPUserResource = new SPUserResource(attribute, "", type, userResources.Parent);
		foreach (XmlNode childNode in resourceData.ChildNodes)
		{
			SPGlobal.GetNamedIntItem(childNode, "Language", out var iValue);
			sPUserResource.SetValueForUICulture(new CultureInfo(iValue), SPGlobal.GetNamedStringItem(childNode, "Value"));
		}
		try
		{
			sPUserResource.Add();
		}
		catch (Exception ex)
		{
			if (ex is SqlException ex2 && (ex2.Number == 2601 || ex2.Number == 2627))
			{
				settings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, ex2, throwNewException: false);
				return;
			}
			settings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Could not add User Resource because: {0}", new object[1] { ex.Message }));
			if (settings.HaltOnWarning)
			{
				throw;
			}
		}
	}

	private void UpdateUserResource(SPUserResource userResource, XmlElement resourceData, SPImportSettings settings)
	{
		if (!resourceData.HasChildNodes)
		{
			return;
		}
		foreach (XmlNode childNode in resourceData.ChildNodes)
		{
			SPGlobal.GetNamedIntItem(childNode, "Language", out var iValue);
			userResource.SetValueForUICulture(new CultureInfo(iValue), SPGlobal.GetNamedStringItem(childNode, "Value"));
		}
		try
		{
			userResource.Update();
		}
		catch (Exception ex)
		{
			settings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Could not update User Resource because: {0}", new object[1] { ex.Message }));
			if (settings.HaltOnWarning)
			{
				throw;
			}
		}
	}
}
