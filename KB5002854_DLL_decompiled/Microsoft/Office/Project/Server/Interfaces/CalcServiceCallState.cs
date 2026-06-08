using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Interfaces;

[DataContract]
internal class CalcServiceCallState
{
	[DataMember]
	internal Guid CallingUserUid;

	[DataMember]
	internal Guid SiteUid;

	[DataMember]
	internal SPUrlZone UrlZone;
}
