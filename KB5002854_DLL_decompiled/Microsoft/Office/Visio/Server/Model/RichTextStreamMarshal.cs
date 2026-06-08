using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class RichTextStreamMarshal
{
	[MarshalAs(UnmanagedType.LPWStr)]
	private string rawText;

	[MarshalAs(UnmanagedType.I4)]
	private int numCharRuns;

	private IntPtr charRunsPtr;

	[MarshalAs(UnmanagedType.I4)]
	private int numParaRuns;

	private IntPtr paraRunsPtr;

	[MarshalAs(UnmanagedType.I4)]
	private int numTabRuns;

	private IntPtr tabRunsPtr;

	public RichTextStreamMarshal(Shape shape)
	{
		rawText = shape.RichText.GetPlainText(shape);
		int charRunsCount = 0;
		int paraRunsCount = 0;
		int tabRunsCount = 0;
		List<int> charRuns = new List<int>();
		List<int> paraRuns = new List<int>();
		List<int> tabRuns = new List<int>();
		checked
		{
			RTTokenAction action = delegate(RichTextToken token)
			{
				switch (token.GetTypeCode())
				{
				case RichTextToken.TypeCode.CharacterFormat:
					if (charRunsCount > 0)
					{
						charRuns.Add(charRunsCount);
						charRunsCount = 0;
					}
					break;
				case RichTextToken.TypeCode.ParagraphFormat:
					if (paraRunsCount > 0)
					{
						paraRuns.Add(charRunsCount);
						paraRunsCount = 0;
					}
					break;
				case RichTextToken.TypeCode.TabFormat:
					if (tabRunsCount > 0)
					{
						tabRuns.Add(charRunsCount);
						tabRunsCount = 0;
					}
					break;
				case RichTextToken.TypeCode.PlainText:
					charRunsCount += ((PlainTextToken)token).Text.Length;
					paraRunsCount += ((PlainTextToken)token).Text.Length;
					tabRunsCount += ((PlainTextToken)token).Text.Length;
					break;
				case RichTextToken.TypeCode.TextField:
					break;
				}
			};
			shape.RichText.Iterate(action);
			charRuns.Add(charRunsCount + 1);
			paraRuns.Add(paraRunsCount + 1);
			tabRuns.Add(tabRunsCount + 1);
			InitializeRuns(charRuns, ref charRunsPtr, ref numCharRuns);
			InitializeRuns(paraRuns, ref paraRunsPtr, ref numParaRuns);
			InitializeRuns(tabRuns, ref tabRunsPtr, ref numTabRuns);
		}
	}

	public RichTextStreamMarshal()
	{
	}

	private void InitializeRuns(List<int> run, ref IntPtr runPtr, ref int runCount)
	{
		runCount = run.Count;
		checked
		{
			if (runCount > 0)
			{
				int num = Marshal.SizeOf((object)run[0]);
				int cb = num * runCount;
				runPtr = Marshal.AllocHGlobal(cb);
				long num2 = runPtr.ToInt64();
				int[] array = run.ToArray();
				for (int i = 0; i < runCount; i++)
				{
					Marshal.StructureToPtr((object)array[i], new IntPtr(num2 + i * num), fDeleteOld: false);
				}
			}
		}
	}
}
