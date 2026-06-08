using System;
using System.Data;

namespace Microsoft.Office.Server.WebControls;

[Serializable]
internal class DataSetSessionBlock : ICustomSessionBlock
{
	public DataSet Data;
}
