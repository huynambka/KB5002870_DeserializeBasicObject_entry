using System;
using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.TextServices;

internal sealed class TextFaceTable : IDisposable
{
	private MTextFaceTable textFaceTable;

	internal TextFaceTable()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		textFaceTable = new MTextFaceTable();
	}

	internal MTextFaceTable GetMTextFaceTable()
	{
		return textFaceTable;
	}

	public void Dispose()
	{
		textFaceTable.Dispose();
	}
}
