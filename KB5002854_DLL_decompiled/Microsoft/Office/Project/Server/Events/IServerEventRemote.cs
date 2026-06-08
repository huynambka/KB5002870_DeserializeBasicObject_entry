using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal interface IServerEventRemote
{
	void FirePostDelegate(PSContextInfo contextInfo, string name, IPostEventArgs args);

	IPreEventArgs FirePreDelegate(PSContextInfo contextInfo, string name, IPreEventArgs args);
}
