using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018A7 RID: 6311
	internal class UserCustomActionSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FFC3 RID: 65475 RVA: 0x00649B9C File Offset: 0x00647D9C
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			if (obj == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603064U, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
			}
			if (info == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603065U, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
			}
			SPImportSettings spimportSettings = null;
			if (context.Context != null)
			{
				ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
				spimportSettings = importStreamingContext.Settings;
			}
			if (spimportSettings.IncludeUserCustomAction == SPIncludeUserCustomAction.None)
			{
				return null;
			}
			XmlElement xmlElement = (XmlElement)info.GetValue("UserCustomAction", typeof(XmlElement));
			SPUserCustomActionCollection userCustomActionCollection = UserCustomActionSerializer.GetUserCustomActionCollection(xmlElement, obj, spimportSettings);
			if (userCustomActionCollection != null)
			{
				UserCustomActionSerializer.AddUserCustomAction(userCustomActionCollection, xmlElement, spimportSettings, info);
			}
			return null;
		}

		// Token: 0x0600FFC4 RID: 65476 RVA: 0x00649C48 File Offset: 0x00647E48
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603066U, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
			}
			if (info == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603248U, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
			}
			if (obj is DataRow)
			{
				this.GetDataFromDataSet(obj, info, context);
				return;
			}
			if (obj is SPUserCustomAction)
			{
				this.GetDataFromObjectModel(obj, info, context);
				return;
			}
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603249U, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentException));
		}

		// Token: 0x0600FFC5 RID: 65477 RVA: 0x00649CDC File Offset: 0x00647EDC
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603250U, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
			}
			if (info == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603251U, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
			}
			DataRow dataRow = obj as DataRow;
			if (dataRow == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603252U, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentException));
			}
			info.AddValue("Id", dataRow.ItemArray[0]);
			info.AddValue("Version", dataRow.ItemArray[3]);
			string text = (string)dataRow.ItemArray[2];
			using (StringReader stringReader = new StringReader(text))
			{
				using (XmlReader xmlReader = XmlReader.Create(stringReader))
				{
					while (xmlReader.Read())
					{
						if (xmlReader.IsStartElement("CustomAction", "http://schemas.microsoft.com/sharepoint/"))
						{
							info.AddValue("CustomAction", new XmlString(xmlReader.ReadOuterXml(), XmlStringType.Element), typeof(XmlString));
							break;
						}
					}
				}
			}
		}

		// Token: 0x0600FFC6 RID: 65478 RVA: 0x00649E08 File Offset: 0x00648008
		protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603253U, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentNullException));
			}
			if (info == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603254U, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
			}
			SPUserCustomAction spuserCustomAction = obj as SPUserCustomAction;
			if (spuserCustomAction == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603255U, ULSCat.msoulscat_WSS_Topology, "obj", typeof(ArgumentException));
			}
			if (spuserCustomAction.SolutionWebId != Guid.Empty)
			{
				return;
			}
			info.AddValue("Id", spuserCustomAction.Id.ToString("B"));
			info.AddValue("Version", spuserCustomAction.VersionOfUserCustomAction.ToString());
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.OmitXmlDeclaration = true;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings))
				{
					spuserCustomAction.WritePropertiesToXml(xmlWriter, CultureInfo.InvariantCulture, null);
				}
				info.AddValue("CustomAction", new XmlString(stringWriter.ToString(), XmlStringType.Element), typeof(XmlString));
			}
		}

		// Token: 0x0600FFC7 RID: 65479 RVA: 0x00649F6C File Offset: 0x0064816C
		private static SPUserCustomActionCollection GetUserCustomActionCollection(XmlElement xmlUserCustomAction, object obj, SPImportSettings settings)
		{
			SPSite spsite = obj as SPSite;
			if (spsite != null)
			{
				return spsite.UserCustomActions;
			}
			SPWeb spweb = obj as SPWeb;
			if (spweb != null)
			{
				return spweb.UserCustomActions;
			}
			SPList splist = obj as SPList;
			if (splist != null)
			{
				return splist.UserCustomActions;
			}
			if (settings != null && xmlUserCustomAction != null)
			{
				string attribute = xmlUserCustomAction.GetAttribute("Id");
				string @string = SPResource.GetString("FailedToImportSPUserCustomActionsNotSupported", new object[] { "SPUserCustomActions", "SPUserCustomActions" });
				SPImportObject spimportObject = new SPImportObject();
				spimportObject.SourceUrl = attribute;
				settings.Logger.Log(DeploymentLogSeverity.Error, spimportObject, @string);
				if (settings.HaltOnNonfatalError)
				{
					throw new SPException(@string);
				}
			}
			return null;
		}

		// Token: 0x0600FFC8 RID: 65480 RVA: 0x0064A018 File Offset: 0x00648218
		private static void AddUserCustomAction(SPUserCustomActionCollection userCustomActions, XmlElement userCustomActionData, SPImportSettings settings, SerializationInfo info)
		{
			if (userCustomActions == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603256U, ULSCat.msoulscat_WSS_Topology, "userCustomActions", typeof(ArgumentNullException));
			}
			if (userCustomActionData == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603257U, ULSCat.msoulscat_WSS_Topology, "userCustomActionData", typeof(ArgumentNullException));
			}
			if (info == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1647603297U, ULSCat.msoulscat_WSS_Topology, "info", typeof(ArgumentNullException));
			}
			string attribute = userCustomActionData.GetAttribute("Id");
			Guid guid = new Guid(attribute);
			string attribute2 = userCustomActionData.GetAttribute("Version");
			try
			{
				SPUserCustomAction spuserCustomAction = userCustomActions[guid];
				if (spuserCustomAction == null)
				{
					spuserCustomAction = userCustomActions.Add(guid, userCustomActionData.OuterXml, attribute2, true);
				}
				else
				{
					SPUserCustomAction spuserCustomAction2 = userCustomActions.CreateUserCustomActionFromMarkup(guid, userCustomActionData.OuterXml, false, attribute2, true, Guid.Empty);
					spuserCustomAction.CopyFrom(spuserCustomAction2);
				}
				spuserCustomAction.Update();
			}
			catch (Exception ex)
			{
				if (settings == null)
				{
					throw;
				}
				string @string = SPResource.GetString("FailedToImportSPUserCustomActionsUnknownFailure", new object[] { "SPUserCustomAction", attribute, ex.Message });
				settings.Logger.Log(DeploymentLogSeverity.Warning, @string);
				if (settings.HaltOnWarning)
				{
					throw;
				}
			}
		}
	}
}
