using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Search.Platform.Parallax.DataLoad;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal class StringDataLoader : DataLoader
{
	private string datasourceName;

	private string datasourceContent;

	private IEnumerable<string> DataSourceNames
	{
		get
		{
			yield return datasourceName;
		}
	}

	internal StringDataLoader(string datasourceName, string datasourceContent)
	{
		this.datasourceName = datasourceName;
		this.datasourceContent = datasourceContent;
	}

	protected override void OnInitialized()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		((DataLoader)this).ExecuteTransaction((TransactionHandler)delegate(TransactionContext context)
		{
			Func<TextReader> func = () => new StringReader(datasourceContent);
			context.LoadDataSource(datasourceName, func);
			return (TransactionResult)0;
		}, DataSourceNames);
	}
}
