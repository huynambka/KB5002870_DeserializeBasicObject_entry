using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal interface IWorkerChannelFactory : IDisposable
{
	IWorkerChannel CreateChannel();
}
