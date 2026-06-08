using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.Transformers;
using Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

internal class StemmerAdapter : IWordFormSink, IDisposable
{
	private const int MaximumTokenLength = 100;

	private static readonly string ComponentName = typeof(StemmerAdapter).FullName;

	private ITransformer tokenTranformation = TransformerFactory.Instance.Get((Transformation)3);

	private ITransformer lowercaseDiacriticsRemove = TransformerFactory.Instance.Get((Transformation)2);

	private string input;

	private string normalizedLowercasedInput;

	internal List<string> WordFormList { get; private set; }

	internal StemmerAdapter()
	{
		WordFormList = new List<string>();
	}

	internal void Stem(SeekableTextReader reader, IStemmer stemmer)
	{
		WordFormList.Clear();
		if (100 > reader.Length)
		{
			input = ((TextReader)(object)reader).ReadToEnd();
			string text = tokenTranformation.Normalize(input);
			normalizedLowercasedInput = lowercaseDiacriticsRemove.Normalize(text).Trim();
			stemmer.GenerateWordForms(input, input.Length, this);
		}
	}

	public void PutAltWord(IntPtr inputBuffer, int bufferLength)
	{
		string text = Marshal.PtrToStringUni(inputBuffer, bufferLength);
		string text2 = tokenTranformation.Normalize(text);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2220118u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Normalization of the word form '<name>{0}</name>' results in '<name>{1}</name>' (input is '<name>{2}</name>', normalized: '<name>{3}</name>').", new object[4] { text, text2, input, normalizedLowercasedInput });
		}
		if (text2 == input)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2220119u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Dropped the word form '<name>{0}</name>' after normalization (identical to input '<name>{1}</name>').", new object[2] { text, input });
			}
		}
		else if (text2 == normalizedLowercasedInput)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2220120u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Dropped the word form '<name>{0}</name>' after normalization (identical to normalized input '<name>{1}</name>').", new object[2] { text, normalizedLowercasedInput });
			}
		}
		else if (WordFormList.Contains(text2))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				if (text == text2)
				{
					ULS.SendTraceTag(2220121u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Dropped the word form '<name>{0}</name>' since after normalization an identical form already exists (input '<name>{1}</name>').", new object[2] { text2, input });
				}
				else
				{
					ULS.SendTraceTag(2220122u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Dropped the normalized word form '<name>{0}</name>' since an identical form already exists (original word form '<name>{1}</name>' for input '<name>{2}</name>').", new object[3] { text2, text, input });
				}
			}
		}
		else
		{
			WordFormList.Add(text2);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2220123u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Adding word form '<name>{0}</name>'", new object[1] { text2 });
			}
		}
	}

	public void PutWord(IntPtr inputBuffer, int bufferLength)
	{
	}

	public void Dispose()
	{
		tokenTranformation = null;
		lowercaseDiacriticsRemove = null;
	}
}
