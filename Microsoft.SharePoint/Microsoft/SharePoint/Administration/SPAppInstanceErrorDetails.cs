using System;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001D87 RID: 7559
	[ClientCallableType(Name = "AppInstanceErrorDetails", ServerTypeId = "{E1EE83CD-B0A5-4F57-A10C-5BCC11EB1C69}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
	[DataContract]
	public class SPAppInstanceErrorDetails
	{
		// Token: 0x17005A7B RID: 23163
		// (get) Token: 0x06012A90 RID: 76432 RVA: 0x00725713 File Offset: 0x00723913
		// (set) Token: 0x06012A91 RID: 76433 RVA: 0x0072571B File Offset: 0x0072391B
		[DataMember]
		[ClientCallableProperty]
		public SPAppInstanceErrorType ErrorType { get; internal set; }

		// Token: 0x17005A7C RID: 23164
		// (get) Token: 0x06012A92 RID: 76434 RVA: 0x00725724 File Offset: 0x00723924
		// (set) Token: 0x06012A93 RID: 76435 RVA: 0x0072572C File Offset: 0x0072392C
		[IgnoreDataMember]
		internal Type ErrorSource { get; set; }

		// Token: 0x17005A7D RID: 23165
		// (get) Token: 0x06012A94 RID: 76436 RVA: 0x00725738 File Offset: 0x00723938
		[IgnoreDataMember]
		[ClientCallableProperty]
		public string ErrorTypeName
		{
			get
			{
				switch (this.ErrorType)
				{
				default:
					return SPResource.GetString("AppLifecycleErrorType_Transient", new object[0]);
				case SPAppInstanceErrorType.Configuration:
					return SPResource.GetString("AppLifecycleErrorType_Configuration", new object[0]);
				case SPAppInstanceErrorType.App:
					return SPResource.GetString("AppLifecycleErrorType_App", new object[0]);
				}
			}
		}

		// Token: 0x17005A7E RID: 23166
		// (get) Token: 0x06012A95 RID: 76437 RVA: 0x00725790 File Offset: 0x00723990
		[ClientCallableProperty]
		[IgnoreDataMember]
		public string ErrorDetail
		{
			get
			{
				return SPResource.GetString(this.ErrorDetailToken, new object[0]);
			}
		}

		// Token: 0x17005A7F RID: 23167
		// (get) Token: 0x06012A96 RID: 76438 RVA: 0x007257A3 File Offset: 0x007239A3
		// (set) Token: 0x06012A97 RID: 76439 RVA: 0x007257AB File Offset: 0x007239AB
		[DataMember]
		internal string ErrorDetailToken { get; set; }

		// Token: 0x17005A80 RID: 23168
		// (get) Token: 0x06012A98 RID: 76440 RVA: 0x007257B4 File Offset: 0x007239B4
		// (set) Token: 0x06012A99 RID: 76441 RVA: 0x007257BC File Offset: 0x007239BC
		[ClientCallableProperty]
		[DataMember]
		public Guid CorrelationId { get; internal set; }

		// Token: 0x17005A81 RID: 23169
		// (get) Token: 0x06012A9A RID: 76442 RVA: 0x007257C5 File Offset: 0x007239C5
		[ClientCallableProperty]
		[IgnoreDataMember]
		public string ExceptionMessage
		{
			get
			{
				if (SPFarm.Local.CurrentUserIsAdministrator())
				{
					return this.exceptionDetailedMessage;
				}
				return this.exceptionMessage;
			}
		}

		// Token: 0x17005A82 RID: 23170
		// (get) Token: 0x06012A9B RID: 76443 RVA: 0x007257E0 File Offset: 0x007239E0
		[IgnoreDataMember]
		internal string ExceptionMessageShort
		{
			get
			{
				return this.exceptionMessage;
			}
		}

		// Token: 0x17005A83 RID: 23171
		// (get) Token: 0x06012A9C RID: 76444 RVA: 0x007257E8 File Offset: 0x007239E8
		[IgnoreDataMember]
		[ClientCallableProperty]
		public string SourceName
		{
			get
			{
				switch (this.Source)
				{
				default:
					return SPResource.GetString("AppLifecycleComponent_SharePoint", new object[0]);
				case SPAppInstanceErrorSource.AppWeb:
					return SPResource.GetString("AppLifecycleComponent_UserCode", new object[0]);
				case SPAppInstanceErrorSource.ParentWeb:
					return SPResource.GetString("AppLifecycleComponent_WebDeployment", new object[0]);
				case SPAppInstanceErrorSource.RemoteWebSite:
					return SPResource.GetString("AppLifecycleComponent_RemoteWebHost", new object[0]);
				case SPAppInstanceErrorSource.Database:
					return SPResource.GetString("AppLifecycleComponent_Database", new object[0]);
				case SPAppInstanceErrorSource.OfficeExtension:
					return SPResource.GetString("AppLifecycleComponent_OfficeExtensions", new object[0]);
				case SPAppInstanceErrorSource.EventCallouts:
					return SPResource.GetString("AppLifecycleComponent_EventCallouts", new object[0]);
				case SPAppInstanceErrorSource.Finalization:
					return SPResource.GetString("AppLifecycleComponent_FinalFixup", new object[0]);
				}
			}
		}

		// Token: 0x17005A84 RID: 23172
		// (get) Token: 0x06012A9D RID: 76445 RVA: 0x007258AC File Offset: 0x00723AAC
		// (set) Token: 0x06012A9E RID: 76446 RVA: 0x00725A26 File Offset: 0x00723C26
		[DataMember]
		[ClientCallableProperty]
		public SPAppInstanceErrorSource Source
		{
			get
			{
				if (this.source == null)
				{
					if (this.ErrorSource == typeof(SPAppLifecycleEventCalloutTask))
					{
						this.source = new SPAppInstanceErrorSource?(SPAppInstanceErrorSource.EventCallouts);
					}
					else if (this.ErrorSource == typeof(SPTargetWebDeploymentGroup))
					{
						this.source = new SPAppInstanceErrorSource?(SPAppInstanceErrorSource.ParentWeb);
					}
					else if (this.ErrorSource == typeof(SPOfficeExtensionDeploymentGroup))
					{
						this.source = new SPAppInstanceErrorSource?(SPAppInstanceErrorSource.OfficeExtension);
					}
					else if (this.ErrorSource == typeof(SPRemoteWebSiteDeploymentGroup))
					{
						this.source = new SPAppInstanceErrorSource?(SPAppInstanceErrorSource.RemoteWebSite);
					}
					else if (this.ErrorSource == typeof(SPDatabaseDeploymentGroup))
					{
						this.source = new SPAppInstanceErrorSource?(SPAppInstanceErrorSource.Database);
					}
					else if (this.ErrorSource == typeof(SPUserCodeSolutionDeploymentGroup))
					{
						this.source = new SPAppInstanceErrorSource?(SPAppInstanceErrorSource.AppWeb);
					}
					else if (this.ErrorSource == typeof(FinalFixupTask))
					{
						this.source = new SPAppInstanceErrorSource?(SPAppInstanceErrorSource.Finalization);
					}
					else
					{
						this.source = new SPAppInstanceErrorSource?(SPAppInstanceErrorSource.Common);
					}
					ULS.SendTraceTag(2376225U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Mapped source type '{0}' to source enum '{1}'", new object[]
					{
						this.ErrorSource,
						this.source.Value
					});
				}
				return this.source.Value;
			}
			set
			{
				this.source = new SPAppInstanceErrorSource?(value);
			}
		}

		// Token: 0x06012A9F RID: 76447 RVA: 0x00725A34 File Offset: 0x00723C34
		internal string ToXml()
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				SPAppInstanceErrorDetails.serializer.WriteObject(memoryStream, this);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				using (StreamReader streamReader = new StreamReader(memoryStream))
				{
					text = streamReader.ReadToEnd();
				}
			}
			return text;
		}

		// Token: 0x06012AA0 RID: 76448 RVA: 0x00725AA0 File Offset: 0x00723CA0
		internal static SPAppInstanceErrorDetails FromXml(string xml)
		{
			SPAppInstanceErrorDetails spappInstanceErrorDetails;
			using (StringReader stringReader = new StringReader(xml))
			{
				using (XmlReader xmlReader = XmlReader.Create(stringReader))
				{
					spappInstanceErrorDetails = (SPAppInstanceErrorDetails)SPAppInstanceErrorDetails.serializer.ReadObject(xmlReader);
				}
			}
			return spappInstanceErrorDetails;
		}

		// Token: 0x06012AA1 RID: 76449 RVA: 0x00725B00 File Offset: 0x00723D00
		internal static SPAppInstanceErrorDetails Create(SPAppInstanceErrorType type, Type source, string detailToken)
		{
			return new SPAppInstanceErrorDetails
			{
				ErrorType = type,
				ErrorSource = source,
				ErrorDetailToken = detailToken,
				CorrelationId = ULS.CorrelationGetVisibleID()
			};
		}

		// Token: 0x06012AA2 RID: 76450 RVA: 0x00725B34 File Offset: 0x00723D34
		internal void SetException(Exception e)
		{
			if (this.ErrorSource == typeof(SPUserCodeSolutionDeploymentGroup) && e is SqlException)
			{
				this.exceptionMessage = SPResource.GetString("AppWebDeploymentGenericStringForSqlErrors", new object[0]);
			}
			else
			{
				this.exceptionMessage = e.Message;
			}
			this.exceptionDetailedMessage = e.ToString();
		}

		// Token: 0x0400C504 RID: 50436
		private static DataContractSerializer serializer = new DataContractSerializer(typeof(SPAppInstanceErrorDetails));

		// Token: 0x0400C505 RID: 50437
		private SPAppInstanceErrorSource? source;

		// Token: 0x0400C506 RID: 50438
		[DataMember]
		private string exceptionMessage;

		// Token: 0x0400C507 RID: 50439
		[DataMember]
		private string exceptionDetailedMessage;
	}
}
