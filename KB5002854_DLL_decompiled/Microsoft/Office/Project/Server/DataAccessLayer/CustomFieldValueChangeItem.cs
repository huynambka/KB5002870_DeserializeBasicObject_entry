using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal abstract class CustomFieldValueChangeItem<T>
{
	public T Change { get; protected set; }

	internal CustomFieldValueChangeItem()
	{
	}

	internal abstract void ProcessParameters(List<SProcCommand.Parameter> parameters, BatchChangeType changeType);

	internal void Initialize(List<SProcCommand.Parameter> parameters, BatchChangeType changeType)
	{
		try
		{
			ProcessParameters(parameters, changeType);
		}
		catch (InvalidCastException ex)
		{
			ULS.SendTraceTag(925977u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Unexpected, "Project Failed reading parameters with changetype={0} with this Error={1}", changeType.ToString(), ex.Message);
		}
	}

	protected int GetParameterValue(SProcCommand.Parameter parameter)
	{
		return parameter.DbType switch
		{
			DbType.Int32 => (int)parameter.Value, 
			DbType.Byte => (byte)parameter.Value, 
			_ => throw new InvalidCastException(string.Format(CultureInfo.InvariantCulture, "Type {0} is unhandled", new object[1] { parameter.DbType })), 
		};
	}

	protected int? GetNullIntParameterValue(SProcCommand.Parameter parameter)
	{
		return parameter.DbType switch
		{
			DbType.Int32 => (int?)parameter.Value, 
			DbType.Byte => (byte)parameter.Value, 
			_ => throw new InvalidCastException(string.Format(CultureInfo.InvariantCulture, "Type {0} is unhandled", new object[1] { parameter.DbType })), 
		};
	}
}
