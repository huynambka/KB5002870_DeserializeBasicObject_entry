using System;
using System.Drawing;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class DataGraphicsColorTable
{
	private int[] colorTable;

	internal int[] ColorTable => colorTable;

	internal void Load(string tableAsString)
	{
		ULS.SendTraceTag(1647601714u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataGraphicsColorTable.Load");
		if (tableAsString == null)
		{
			return;
		}
		colorTable = null;
		char[] separator = new char[1] { ' ' };
		string[] array = tableAsString.Split(separator);
		int num = array.Length;
		if (num > 0)
		{
			colorTable = (int[])Array.CreateInstance(typeof(int), num);
			int i = 0;
			char[] separator2 = new char[1] { ',' };
			for (; i < num; i = checked(i + 1))
			{
				string text = array[i];
				string[] array2 = text.Split(separator2);
				int num2 = array2.Length;
				int num3 = 0;
				if (num2 == 3)
				{
					int red = Convert.ToInt32(array2[0], CultureInfo.InvariantCulture);
					int green = Convert.ToInt32(array2[1], CultureInfo.InvariantCulture);
					int blue = Convert.ToInt32(array2[2], CultureInfo.InvariantCulture);
					num3 = Color.FromArgb(red, green, blue).ToArgb();
				}
				else
				{
					ULS.SendTraceTag(1714972276u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "An rgb entry in DataGraphicsColorTable does not have 3 components");
				}
				colorTable[i] = num3;
			}
		}
		else
		{
			ULS.SendTraceTag(909206899u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "The length for tableOfRGBEntries in DataGraphicsColorTable is not positive");
		}
	}

	internal int GetColorFromIndex(int index)
	{
		int result = 0;
		if (index < colorTable.Length)
		{
			result = colorTable[index];
		}
		return result;
	}
}
