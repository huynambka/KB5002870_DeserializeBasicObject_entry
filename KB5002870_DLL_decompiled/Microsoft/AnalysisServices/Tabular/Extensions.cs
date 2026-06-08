using System.Collections;
using System.Text;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

internal static class Extensions
{
	internal static Database GetTomDatabase(this Database coreDatabase)
	{
		return (Database)(object)coreDatabase;
	}

	internal static Server GetTomServer(this Server coreServer)
	{
		return (Server)(object)coreServer;
	}

	internal static string GetAggregatedMessage(this XmlaResultCollection result)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < result.Count; i++)
		{
			XmlaResult val = result[i];
			foreach (XmlaMessage item in (IEnumerable)val.Messages)
			{
				XmlaMessage val2 = item;
				stringBuilder.AppendLine(val2.Description);
			}
		}
		return stringBuilder.ToString();
	}

	internal static TxSavepoint GetSavepointByName(this TxManager txManager, string savepointName)
	{
		TxSavepoint txSavepoint = null;
		txSavepoint = txManager.CurrentSavepoint;
		while (txSavepoint != null && txSavepoint.Name != savepointName)
		{
			txSavepoint = txSavepoint.Prev;
		}
		return txSavepoint;
	}

	internal static TxSavepoint GetSyncedSavepoint(this TxManager txManager)
	{
		return txManager.GetSavepointByName("Synced");
	}

	internal static TxSavepoint GetModifiedSavepoint(this TxManager txManager)
	{
		return txManager.GetSavepointByName("Modified");
	}

	internal static TxSavepoint GetBeginTxSavepoint(this TxManager txManager)
	{
		return txManager.GetSavepointByName("BeginTransaction");
	}

	internal static ITxObjectBody FindNextBody(this ITxObjectBody body)
	{
		ITxObjectBody body2 = body.Owner.Body;
		if (body2 == body)
		{
			return null;
		}
		ITxObjectBody txObjectBody = null;
		for (ITxObjectBody txObjectBody2 = body2; txObjectBody2 != null; txObjectBody2 = txObjectBody2.CreatedFrom)
		{
			if (txObjectBody2.CreatedFrom == body)
			{
				txObjectBody = txObjectBody2;
				break;
			}
		}
		if (txObjectBody == null)
		{
			return null;
		}
		return txObjectBody;
	}

	internal static string ToJsonCase(this string csName)
	{
		Utils.Verify(csName.Length != 2 || csName != csName.ToUpper(), $"Identifier '{csName}' cannot be converted to Json case and then back to C# case");
		return csName.Substring(0, 1).ToLower() + csName.Substring(1);
	}

	internal static string ToCSharpCase(this string jsonName)
	{
		return jsonName.Substring(0, 1).ToUpper() + jsonName.Substring(1);
	}
}
