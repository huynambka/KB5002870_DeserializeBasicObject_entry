using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class UserCustomActionSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		if (obj == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603064u, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
		}
		if (info == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603065u, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
		}
		SPImportSettings sPImportSettings = null;
		if (context.Context != null)
		{
			ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
			sPImportSettings = importStreamingContext.Settings;
		}
		if (sPImportSettings.IncludeUserCustomAction == SPIncludeUserCustomAction.None)
		{
			return null;
		}
		XmlElement xmlElement = (XmlElement)info.GetValue("UserCustomAction", typeof(XmlElement));
		SPUserCustomActionCollection userCustomActionCollection = GetUserCustomActionCollection(xmlElement, obj, sPImportSettings);
		if (userCustomActionCollection != null)
		{
			AddUserCustomAction(userCustomActionCollection, xmlElement, sPImportSettings, info);
		}
		return null;
	}

	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603066u, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
		}
		if (info == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603248u, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
		}
		if (obj is DataRow)
		{
			GetDataFromDataSet(obj, info, context);
		}
		else if (obj is SPUserCustomAction)
		{
			GetDataFromObjectModel(obj, info, context);
		}
		else
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603249u, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentException));
		}
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603250u, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
		}
		if (info == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603251u, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
		}
		DataRow dataRow = obj as DataRow;
		if (dataRow == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603252u, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentException));
		}
		info.AddValue("Id", dataRow.ItemArray[0]);
		info.AddValue("Version", dataRow.ItemArray[3]);
		string s = (string)dataRow.ItemArray[2];
		using StringReader input = new StringReader(s);
		using XmlReader xmlReader = XmlReader.Create(input);
		while (xmlReader.Read())
		{
			if (xmlReader.IsStartElement("CustomAction", "http://schemas.microsoft.com/sharepoint/"))
			{
				info.AddValue("CustomAction", new XmlString(xmlReader.ReadOuterXml(), XmlStringType.Element), typeof(XmlString));
				break;
			}
		}
	}

	protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603253u, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
		}
		if (info == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603254u, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
		}
		SPUserCustomAction sPUserCustomAction = obj as SPUserCustomAction;
		if (sPUserCustomAction == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603255u, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentException));
		}
		if (sPUserCustomAction.SolutionWebId != Guid.Empty)
		{
			return;
		}
		info.AddValue("Id", sPUserCustomAction.Id.ToString("B"));
		info.AddValue("Version", sPUserCustomAction.VersionOfUserCustomAction.ToString());
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlWriter writer = XmlWriter.Create(stringWriter, xmlWriterSettings))
		{
			sPUserCustomAction.WritePropertiesToXml(writer, CultureInfo.InvariantCulture, null);
		}
		info.AddValue("CustomAction", new XmlString(stringWriter.ToString(), XmlStringType.Element), typeof(XmlString));
	}

	private static SPUserCustomActionCollection GetUserCustomActionCollection(XmlElement xmlUserCustomAction, object obj, SPImportSettings settings)
	{
		if (obj is SPSite sPSite)
		{
			return sPSite.UserCustomActions;
		}
		if (obj is SPWeb sPWeb)
		{
			return sPWeb.UserCustomActions;
		}
		if (obj is SPList sPList)
		{
			return sPList.UserCustomActions;
		}
		if (settings != null && xmlUserCustomAction != null)
		{
			string attribute = xmlUserCustomAction.GetAttribute("Id");
			string text = SPResource.GetString("FailedToImportSPUserCustomActionsNotSupported", "SPUserCustomActions", "SPUserCustomActions");
			SPImportObject sPImportObject = new SPImportObject();
			sPImportObject.SourceUrl = attribute;
			settings.Logger.Log(DeploymentLogSeverity.Error, sPImportObject, text);
			if (settings.HaltOnNonfatalError)
			{
				throw new SPException(text);
			}
		}
		return null;
	}

	private static void AddUserCustomAction(SPUserCustomActionCollection userCustomActions, XmlElement userCustomActionData, SPImportSettings settings, SerializationInfo info)
	{
		if (userCustomActions == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603256u, ULSCat.msoulscat_WSS_Topology, "userCustomActions", typeof(ArgumentNullException));
		}
		if (userCustomActionData == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603257u, ULSCat.msoulscat_WSS_Topology, "userCustomActionData", typeof(ArgumentNullException));
		}
		if (info == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603297u, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
		}
		SPUserCustomAction sPUserCustomAction = null;
		string attribute = userCustomActionData.GetAttribute("Id");
		Guid guid = new Guid(attribute);
		string attribute2 = userCustomActionData.GetAttribute("Version");
		try
		{
			sPUserCustomAction = userCustomActions[guid];
			if (sPUserCustomAction == null)
			{
				sPUserCustomAction = userCustomActions.Add(guid, userCustomActionData.OuterXml, attribute2, performFixUp: true);
			}
			else
			{
				SPUserCustomAction toCopy = userCustomActions.CreateUserCustomActionFromMarkup(guid, userCustomActionData.OuterXml, markupIsFromDataBase: false, attribute2, performFixUp: true, Guid.Empty);
				sPUserCustomAction.CopyFrom(toCopy);
			}
			sPUserCustomAction.Update();
		}
		catch (Exception ex)
		{
			if (settings != null)
			{
				string message = SPResource.GetString("FailedToImportSPUserCustomActionsUnknownFailure", "SPUserCustomAction", attribute, ex.Message);
				settings.Logger.Log(DeploymentLogSeverity.Warning, message);
				if (settings.HaltOnWarning)
				{
					throw;
				}
				return;
			}
			throw;
		}
	}
}
