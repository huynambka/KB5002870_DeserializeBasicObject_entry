using System;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "AppInstanceErrorDetails", ServerTypeId = "{E1EE83CD-B0A5-4F57-A10C-5BCC11EB1C69}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
[DataContract]
public class SPAppInstanceErrorDetails
{
	private static DataContractSerializer serializer = new DataContractSerializer(typeof(SPAppInstanceErrorDetails));

	private SPAppInstanceErrorSource? source;

	[DataMember]
	private string exceptionMessage;

	[DataMember]
	private string exceptionDetailedMessage;

	[ClientCallableProperty]
	[DataMember]
	public SPAppInstanceErrorType ErrorType { get; internal set; }

	[IgnoreDataMember]
	internal Type ErrorSource { get; set; }

	[ClientCallableProperty]
	[IgnoreDataMember]
	public string ErrorTypeName => ErrorType switch
	{
		SPAppInstanceErrorType.Configuration => SPResource.GetString("AppLifecycleErrorType_Configuration"), 
		SPAppInstanceErrorType.App => SPResource.GetString("AppLifecycleErrorType_App"), 
		_ => SPResource.GetString("AppLifecycleErrorType_Transient"), 
	};

	[ClientCallableProperty]
	[IgnoreDataMember]
	public string ErrorDetail => SPResource.GetString(ErrorDetailToken);

	[DataMember]
	internal string ErrorDetailToken { get; set; }

	[ClientCallableProperty]
	[DataMember]
	public Guid CorrelationId { get; internal set; }

	[ClientCallableProperty]
	[IgnoreDataMember]
	public string ExceptionMessage
	{
		get
		{
			if (SPFarm.Local.CurrentUserIsAdministrator())
			{
				return exceptionDetailedMessage;
			}
			return exceptionMessage;
		}
	}

	[IgnoreDataMember]
	internal string ExceptionMessageShort => exceptionMessage;

	[ClientCallableProperty]
	[IgnoreDataMember]
	public string SourceName => Source switch
	{
		SPAppInstanceErrorSource.AppWeb => SPResource.GetString("AppLifecycleComponent_UserCode"), 
		SPAppInstanceErrorSource.ParentWeb => SPResource.GetString("AppLifecycleComponent_WebDeployment"), 
		SPAppInstanceErrorSource.RemoteWebSite => SPResource.GetString("AppLifecycleComponent_RemoteWebHost"), 
		SPAppInstanceErrorSource.Database => SPResource.GetString("AppLifecycleComponent_Database"), 
		SPAppInstanceErrorSource.OfficeExtension => SPResource.GetString("AppLifecycleComponent_OfficeExtensions"), 
		SPAppInstanceErrorSource.EventCallouts => SPResource.GetString("AppLifecycleComponent_EventCallouts"), 
		SPAppInstanceErrorSource.Finalization => SPResource.GetString("AppLifecycleComponent_FinalFixup"), 
		_ => SPResource.GetString("AppLifecycleComponent_SharePoint"), 
	};

	[ClientCallableProperty]
	[DataMember]
	public SPAppInstanceErrorSource Source
	{
		get
		{
			if (!source.HasValue)
			{
				if (ErrorSource == typeof(SPAppLifecycleEventCalloutTask))
				{
					source = SPAppInstanceErrorSource.EventCallouts;
				}
				else if (ErrorSource == typeof(SPTargetWebDeploymentGroup))
				{
					source = SPAppInstanceErrorSource.ParentWeb;
				}
				else if (ErrorSource == typeof(SPOfficeExtensionDeploymentGroup))
				{
					source = SPAppInstanceErrorSource.OfficeExtension;
				}
				else if (ErrorSource == typeof(SPRemoteWebSiteDeploymentGroup))
				{
					source = SPAppInstanceErrorSource.RemoteWebSite;
				}
				else if (ErrorSource == typeof(SPDatabaseDeploymentGroup))
				{
					source = SPAppInstanceErrorSource.Database;
				}
				else if (ErrorSource == typeof(SPUserCodeSolutionDeploymentGroup))
				{
					source = SPAppInstanceErrorSource.AppWeb;
				}
				else if (ErrorSource == typeof(FinalFixupTask))
				{
					source = SPAppInstanceErrorSource.Finalization;
				}
				else
				{
					source = SPAppInstanceErrorSource.Common;
				}
				ULS.SendTraceTag(2376225u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Mapped source type '{0}' to source enum '{1}'", ErrorSource, source.Value);
			}
			return source.Value;
		}
		set
		{
			source = value;
		}
	}

	internal string ToXml()
	{
		using MemoryStream memoryStream = new MemoryStream();
		serializer.WriteObject(memoryStream, this);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		using StreamReader streamReader = new StreamReader(memoryStream);
		return streamReader.ReadToEnd();
	}

	internal static SPAppInstanceErrorDetails FromXml(string xml)
	{
		using StringReader input = new StringReader(xml);
		using XmlReader reader = XmlReader.Create(input);
		return (SPAppInstanceErrorDetails)serializer.ReadObject(reader);
	}

	internal static SPAppInstanceErrorDetails Create(SPAppInstanceErrorType type, Type source, string detailToken)
	{
		SPAppInstanceErrorDetails sPAppInstanceErrorDetails = new SPAppInstanceErrorDetails();
		sPAppInstanceErrorDetails.ErrorType = type;
		sPAppInstanceErrorDetails.ErrorSource = source;
		sPAppInstanceErrorDetails.ErrorDetailToken = detailToken;
		sPAppInstanceErrorDetails.CorrelationId = ULS.CorrelationGetVisibleID();
		return sPAppInstanceErrorDetails;
	}

	internal void SetException(Exception e)
	{
		if (ErrorSource == typeof(SPUserCodeSolutionDeploymentGroup) && e is SqlException)
		{
			exceptionMessage = SPResource.GetString("AppWebDeploymentGenericStringForSqlErrors");
		}
		else
		{
			exceptionMessage = e.Message;
		}
		exceptionDetailedMessage = e.ToString();
	}
}
