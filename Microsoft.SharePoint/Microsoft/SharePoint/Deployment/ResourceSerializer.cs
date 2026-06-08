using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017C0 RID: 6080
	internal class ResourceSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FCB9 RID: 64697 RVA: 0x006379D8 File Offset: 0x00635BD8
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			ImportStreamingContext importStreamingContext = (ImportStreamingContext)context.Context;
			SPImportSettings spimportSettings = null;
			if (importStreamingContext != null)
			{
				spimportSettings = importStreamingContext.Settings;
			}
			XmlElement xmlElement = (XmlElement)info.GetValue("Resource", typeof(XmlElement));
			SPUserResourceCollection userResourceCollection = this.GetUserResourceCollection(xmlElement, obj, spimportSettings);
			if (userResourceCollection != null)
			{
				SPUserResource spuserResource = userResourceCollection[xmlElement.GetAttribute("Name")];
				if (spuserResource == null)
				{
					this.AddUserResource(userResourceCollection, xmlElement, spimportSettings);
				}
				else
				{
					this.UpdateUserResource(spuserResource, xmlElement, spimportSettings);
				}
			}
			return null;
		}

		// Token: 0x0600FCBA RID: 64698 RVA: 0x00637A54 File Offset: 0x00635C54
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
				this.GetDataFromDataSet(obj, info, context);
				return;
			}
			if (obj is SPUserResource)
			{
				this.GetDataFromObjectModel(obj, info, context);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600FCBB RID: 64699 RVA: 0x00637AAC File Offset: 0x00635CAC
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			DataRow dataRow = (DataRow)obj;
			DataRow[] childRows = dataRow.GetChildRows("AllResourcesRelation");
			if (childRows.Length > 0)
			{
				info.AddValue("Name", dataRow.ItemArray[1]);
				int num = (((bool)dataRow.ItemArray[2]) ? 1 : 0);
				info.AddValue("Type", num);
				StringBuilder stringBuilder = new StringBuilder();
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
				{
					foreach (DataRow dataRow2 in childRows)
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
			}
		}

		// Token: 0x0600FCBC RID: 64700 RVA: 0x00637C10 File Offset: 0x00635E10
		protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
		{
			SPUserResource spuserResource = (SPUserResource)obj;
			info.AddValue("Name", spuserResource.Name);
			info.AddValue("Type", ((int)spuserResource.Type).ToString());
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
			{
				foreach (KeyValuePair<int, SPUserResourceValue> keyValuePair in spuserResource.ValueDict)
				{
					xmlTextWriter.WriteStartElement("Data");
					xmlTextWriter.WriteAttributeString("Language", keyValuePair.Key.ToString());
					xmlTextWriter.WriteAttributeString("Dirty", keyValuePair.Value.Dirty ? "1" : "0");
					xmlTextWriter.WriteAttributeString("Value", keyValuePair.Value.Value);
					xmlTextWriter.WriteEndElement();
				}
				info.AddValue("Data", new XmlString(stringBuilder.ToString(), XmlStringType.Element), typeof(XmlString));
			}
		}

		// Token: 0x0600FCBD RID: 64701 RVA: 0x00637D48 File Offset: 0x00635F48
		private SPUserResourceCollection GetUserResourceCollection(XmlElement resourcesData, object obj, SPImportSettings settings)
		{
			SPUserResourceCollection spuserResourceCollection = null;
			SPList splist = obj as SPList;
			if (splist != null)
			{
				spuserResourceCollection = splist.UserResources;
			}
			else
			{
				SPWeb spweb = obj as SPWeb;
				if (spweb != null)
				{
					spuserResourceCollection = spweb.UserResources;
				}
			}
			if (spuserResourceCollection == null)
			{
				string attribute = resourcesData.GetAttribute("Name");
				string text = "Invalid object for Resources";
				SPImportObject spimportObject = new SPImportObject();
				spimportObject.SourceUrl = attribute;
				settings.Logger.Log(DeploymentLogSeverity.Error, spimportObject, text);
				if (settings.HaltOnNonfatalError)
				{
					throw new SPException(text);
				}
			}
			return spuserResourceCollection;
		}

		// Token: 0x0600FCBE RID: 64702 RVA: 0x00637DC4 File Offset: 0x00635FC4
		private void AddUserResource(SPUserResourceCollection userResources, XmlElement resourceData, SPImportSettings settings)
		{
			SPUserResource spuserResource = null;
			if (resourceData.HasChildNodes)
			{
				string attribute = resourceData.GetAttribute("Name");
				SPResourceType spresourceType = (SPResourceType)int.Parse(resourceData.GetAttribute("Type"), NumberStyles.None, CultureInfo.InvariantCulture);
				spuserResource = new SPUserResource(attribute, "", spresourceType, userResources.Parent);
				foreach (object obj in resourceData.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					int num;
					SPGlobal.GetNamedIntItem(xmlNode, "Language", out num);
					spuserResource.SetValueForUICulture(new CultureInfo(num), SPGlobal.GetNamedStringItem(xmlNode, "Value"));
				}
				try
				{
					spuserResource.Add();
				}
				catch (Exception ex)
				{
					SqlException ex2 = ex as SqlException;
					if (ex2 != null && (ex2.Number == 2601 || ex2.Number == 2627))
					{
						settings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, ex2, false);
					}
					else
					{
						settings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Could not add User Resource because: {0}", new object[] { ex.Message }));
						if (settings.HaltOnWarning)
						{
							throw;
						}
					}
				}
			}
		}

		// Token: 0x0600FCBF RID: 64703 RVA: 0x00637F14 File Offset: 0x00636114
		private void UpdateUserResource(SPUserResource userResource, XmlElement resourceData, SPImportSettings settings)
		{
			if (resourceData.HasChildNodes)
			{
				foreach (object obj in resourceData.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					int num;
					SPGlobal.GetNamedIntItem(xmlNode, "Language", out num);
					userResource.SetValueForUICulture(new CultureInfo(num), SPGlobal.GetNamedStringItem(xmlNode, "Value"));
				}
				try
				{
					userResource.Update();
				}
				catch (Exception ex)
				{
					settings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Could not update User Resource because: {0}", new object[] { ex.Message }));
					if (settings.HaltOnWarning)
					{
						throw;
					}
				}
			}
		}
	}
}
