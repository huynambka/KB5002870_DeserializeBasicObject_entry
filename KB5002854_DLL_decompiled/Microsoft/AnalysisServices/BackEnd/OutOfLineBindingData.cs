using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class OutOfLineBindingData
{
	public SqlSecureString SecureConnectionString;

	public ExtendedAuthInfo ExtAuthInfo;
}
