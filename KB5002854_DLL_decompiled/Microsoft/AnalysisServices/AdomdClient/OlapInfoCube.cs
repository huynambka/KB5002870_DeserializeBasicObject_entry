using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class OlapInfoCube
{
	private DataRow cubeInfo;

	public string CubeName => cubeInfo["CubeName"].ToString();

	public DateTime LastDataUpdate
	{
		get
		{
			if (cubeInfo["LastDataUpdate"] is DBNull)
			{
				throw new NotSupportedException(SR.NotSupportedByProvider);
			}
			return (DateTime)cubeInfo["LastDataUpdate"];
		}
	}

	public DateTime LastSchemaUpdate
	{
		get
		{
			if (cubeInfo["LastSchemaUpdate"] is DBNull)
			{
				throw new NotSupportedException(SR.NotSupportedByProvider);
			}
			return (DateTime)cubeInfo["LastSchemaUpdate"];
		}
	}

	internal OlapInfoCube(DataRow cubeInfo)
	{
		this.cubeInfo = cubeInfo;
	}
}
