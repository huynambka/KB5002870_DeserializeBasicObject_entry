using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal interface IXLPackage : IDisposable
{
	void EnsureDataConnections();

	Dictionary<string, string> GetDataConnectionsODCs();

	void SetDataConnectionProperties(string connectionId, string connectionString, string commandText, string sourceFile, MetadataXmlHelper.AuthenticationType authType, string ssoId, Dictionary<string, string> attributesValues, bool IsOdataSource);

	void Update();
}
