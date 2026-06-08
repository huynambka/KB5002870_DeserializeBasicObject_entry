using System;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

internal static class FieldHelper
{
	public static void UpdateAfterUpgrade(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		ULS.SendTraceTag(913846584u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FieldHelper.UpdateAfterUpgrade(field = {0} ({1}))", field.InternalName, field.Id.ToString());
		bool pushChangesToLists = field.PushChangesToLists;
		field.PushChangesToLists = true;
		try
		{
			bool flag = field.Sealed;
			if (flag)
			{
				field.Sealed = false;
			}
			field.Update(true);
			if (flag)
			{
				field.Sealed = true;
			}
		}
		finally
		{
			field.PushChangesToLists = pushChangesToLists;
		}
	}

	public static void SetCanToggleHidden(SPField field, bool canToggleHidden, SPLog log)
	{
		log.Info($"Begin FieldHelper.SetCanToggleHidden: field = {field.Title} ({field.Id.ToString()}), canToggleHidden = {canToggleHidden.ToString()}");
		string schemaXml = field.SchemaXml;
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		catch (Exception ex)
		{
			log.Info("XmlDocument.LoadXml threw.  Removing control characters.  Exception: " + ex.ToString());
			using XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(SPStringUtility.RemoveControlChars(schemaXml)));
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader2);
		}
		XmlNode documentElement = xmlDocument.DocumentElement;
		XmlAttributeCollection attributes = documentElement.Attributes;
		XmlNode namedItem = attributes.GetNamedItem("CanToggleHidden");
		bool flag = false;
		if (namedItem == null)
		{
			log.Info("FieldHelper.SetCanToggleHidden: CanToggleHidden is currently not set.");
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("CanToggleHidden");
			xmlAttribute.Value = canToggleHidden.ToString().ToUpper();
			attributes.SetNamedItem(xmlAttribute);
			flag = true;
		}
		else if (!field.CanToggleHidden.Equals(canToggleHidden))
		{
			log.Info($"FieldHelper.SetCanToggleHidden: CanToggleHidden is currently set to '{namedItem.Value}'. Updating.");
			namedItem.Value = canToggleHidden.ToString().ToUpper();
			flag = true;
		}
		else
		{
			log.Info($"FieldHelper.SetCanToggleHidden: field = {field.Title} ({field.Id.ToString()}), canToggleHidden is already = {canToggleHidden.ToString()}.  No update required.");
		}
		if (flag)
		{
			bool flag2 = field.Sealed;
			field.PushChangesToLists = true;
			if (flag2)
			{
				field.Sealed = false;
			}
			field.SchemaXml = xmlDocument.OuterXml;
			field.Update(true);
			if (flag2)
			{
				field.Sealed = true;
			}
		}
		log.Info($"End FieldHelper.SetCanToggleHidden: field = {field.Title} ({field.Id.ToString()}), canToggleHidden = {canToggleHidden.ToString()}");
	}

	public static void SetSourceId(SPField field, string sourceId, SPLog log)
	{
		if (!field.SourceId.Equals(sourceId))
		{
			log.Info($"Begin FieldHelper.SetSourceId: field = {field.Title} ({field.Id.ToString()}), sourceId = {sourceId}");
			string schemaXml = field.SchemaXml;
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			catch (Exception ex)
			{
				log.Info("XmlDocument.LoadXml threw.  Removing control characters.  Exception: " + ex.ToString());
				using XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(SPStringUtility.RemoveControlChars(schemaXml)));
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader2);
			}
			XmlNode documentElement = xmlDocument.DocumentElement;
			XmlAttributeCollection attributes = documentElement.Attributes;
			XmlNode namedItem = attributes.GetNamedItem("SourceID");
			if (namedItem == null)
			{
				log.Info("FieldHelper.SetSourceId: SourceId is currently not set.");
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("SourceID");
				xmlAttribute.Value = sourceId;
				attributes.SetNamedItem(xmlAttribute);
			}
			else
			{
				log.Info($"FieldHelper.SetSourceId: SourceId is currently set to '{namedItem.Value}'. Updating.");
				namedItem.Value = sourceId;
			}
			bool flag = field.Sealed;
			field.PushChangesToLists = true;
			if (flag)
			{
				field.Sealed = false;
			}
			field.SchemaXml = xmlDocument.OuterXml;
			field.Update(true);
			if (flag)
			{
				field.Sealed = true;
			}
		}
		else
		{
			log.Info($"FieldHelper.SetSourceId: field = {field.Title} ({field.Id.ToString()}), sourceId is already = {sourceId}.  Calling Update(true) to push down to lists.");
			bool flag2 = field.Sealed;
			field.PushChangesToLists = true;
			if (flag2)
			{
				field.Sealed = false;
			}
			field.Update(true);
			if (flag2)
			{
				field.Sealed = true;
			}
		}
		log.Info($"End FieldHelper.SetSourceId: field = {field.Title} ({field.Id.ToString()}), sourceId = {sourceId}");
	}
}
