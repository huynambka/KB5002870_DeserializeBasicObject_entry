using System;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ValueTypeConverter(typeof(EngagementSaveConflictException), TargetTypeId = "{33d7a6a8-1b61-42ea-92b7-33f5c069d7c0}")]
internal class EngagementSaveConflictExceptionValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(EngagementSaveConflictException);

	protected override string TargetTypeScriptClientFullName => "PS.EngagementSaveConflictException";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotImplementedException();
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		throw new NotImplementedException();
	}
}
