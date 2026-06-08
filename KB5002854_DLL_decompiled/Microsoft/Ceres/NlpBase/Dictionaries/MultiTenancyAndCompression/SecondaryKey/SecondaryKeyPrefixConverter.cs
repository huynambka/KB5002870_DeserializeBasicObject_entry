using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.NlpBase.Automata;
using Microsoft.Ceres.NlpBase.Dictionaries.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.DictionaryInterface.Resource;
using Microsoft.Ceres.NlpBase.Transformers;
using Microsoft.Ceres.NlpBase.Transformers.Specialized;

namespace Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression.SecondaryKey;

internal class SecondaryKeyPrefixConverter : PipelineStage
{
	private class SecondaryKeyPrefixEncoder : Encoder
	{
		private readonly string keyField;

		private readonly IEnumerable<string> secondaryKeyFields;

		private readonly ITransformer prefixTransformer;

		private IRecord holder;

		private readonly Dictionary<string, string> properties;

		private readonly Dictionary<string, string> replacements;

		private readonly UniqueUtf16SequenceGenerator sequenceGenerator;

		public SecondaryKeyPrefixEncoder(string keyField, IEnumerable<string> secondaryKeyFields)
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected O, but got Unknown
			this.keyField = keyField;
			this.secondaryKeyFields = secondaryKeyFields;
			sequenceGenerator = new UniqueUtf16SequenceGenerator();
			sequenceGenerator.GetNextSequence();
			replacements = new Dictionary<string, string>();
			prefixTransformer = (ITransformer)new PrefixTransformer(new Func<string>[1] { GetPrefix });
			properties = new Dictionary<string, string>();
			if (secondaryKeyFields != null)
			{
				properties["SecondaryKeyPrefixes"] = string.Join(",", secondaryKeyFields);
			}
		}

		public override void RewriteRecord(IUpdateableRecord inputRecord)
		{
			holder = (IRecord)(object)inputRecord;
			string text = prefixTransformer.Normalize(inputRecord[keyField].Value.ToString());
			IUpdateableField obj = inputRecord[keyField];
			IUpdateableStringField val = (IUpdateableStringField)(object)((obj is IUpdateableStringField) ? obj : null);
			if (val != null)
			{
				val.SetPreNormalizedStringValue(text);
			}
			else
			{
				inputRecord[keyField].Value = text;
			}
			foreach (string secondaryKeyField in secondaryKeyFields)
			{
				inputRecord[secondaryKeyField].Value = null;
			}
		}

		public override IDictionary<string, string> GetCompilationProperties()
		{
			return properties;
		}

		public override byte[] GetCompilationResource()
		{
			return Encoding.UTF8.GetBytes(BuildReplacementString());
		}

		private string GetPrefix()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string secondaryKeyField in secondaryKeyFields)
			{
				string uniqueReplacement = GetUniqueReplacement(((object)holder[secondaryKeyField]).ToString());
				stringBuilder.Append(uniqueReplacement);
			}
			return stringBuilder.ToString();
		}

		private string GetUniqueReplacement(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return EmptyReplacement;
			}
			replacements.TryGetValue(input, out var value);
			if (value == null)
			{
				value = sequenceGenerator.GetNextSequence();
				replacements[input] = value;
			}
			return value;
		}

		private string BuildReplacementString()
		{
			if (replacements.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string key in replacements.Keys)
			{
				stringBuilder.Append(StringDictionaryEscape.Escape(key));
				stringBuilder.Append(StringDictionaryEscape.AttributeSeparator);
			}
			return stringBuilder.ToString(0, stringBuilder.Length - 1);
		}
	}

	private class SecondaryKeyPrefixDecoder : Decoder
	{
		private readonly IEnumerable<string> secondaryKeyFields;

		private readonly Dictionary<string, string> replacements;

		private Dictionary<string, string> reversedreplacements;

		private static readonly State NullState = default(State);

		public SecondaryKeyPrefixDecoder(INlpResource nlpResource)
		{
			UniqueUtf16SequenceGenerator sequenceGenerator = new UniqueUtf16SequenceGenerator();
			sequenceGenerator.GetNextSequence();
			secondaryKeyFields = nlpResource.Properties["SecondaryKeyPrefixes"].Split(',').ToList();
			if (nlpResource.HasResource(ResourceName))
			{
				string input = new StreamReader(nlpResource.OpenResource(ResourceName), Encoding.UTF8).ReadToEnd();
				replacements = StringDictionaryEscape.Split(input).ToDictionary((string x) => x, (string y) => sequenceGenerator.GetNextSequence());
			}
			else
			{
				replacements = new Dictionary<string, string>();
			}
		}

		internal SecondaryKeyPrefixDecoder(IList<string> secondaryKeyFields, string concatenatedReplacements)
		{
			UniqueUtf16SequenceGenerator sequenceGenerator = new UniqueUtf16SequenceGenerator();
			sequenceGenerator.GetNextSequence();
			if (!string.IsNullOrEmpty(concatenatedReplacements))
			{
				replacements = StringDictionaryEscape.Split(concatenatedReplacements).ToDictionary((string x) => x, (string y) => sequenceGenerator.GetNextSequence());
			}
			else
			{
				replacements = new Dictionary<string, string>();
			}
		}

		public override State MoveStartState(State state, IReadOnlyDictionary<string, string> metadata)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			string prefixFromMetadata = GetPrefixFromMetadata(metadata);
			if (prefixFromMetadata == null)
			{
				return NullState;
			}
			SeekableStringReader val = new SeekableStringReader(prefixFromMetadata);
			int num;
			while ((num = SeekableTextReaderExtensions.ReadCodePoint((SeekableTextReader)(object)val)) != -1 && ((State)(ref state)).Step(num))
			{
			}
			return state;
		}

		public override KeyValuePair<string, IEnumerable<DictionaryMatch>> RewriteEntry(KeyValuePair<string, IEnumerable<DictionaryMatch>> entry)
		{
			CreateReversedDictionary();
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			int i = 0;
			foreach (string secondaryKeyField in secondaryKeyFields)
			{
				int num = i;
				for (; entry.Key[i] >= '耀'; i++)
				{
				}
				i++;
				string text = entry.Key.Substring(num, i - num);
				try
				{
					list.Add(new KeyValuePair<string, string>(secondaryKeyField, reversedreplacements[text]));
				}
				catch (KeyNotFoundException)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not find secondary key '{0}' in the reverse lookup table! Position = {1}, startPosition = {2}; entry: {3}; secondary key: {4}", BitConverter.ToString(Encoding.UTF8.GetBytes(text)), i, num, entry, secondaryKeyField));
				}
			}
			return new KeyValuePair<string, IEnumerable<DictionaryMatch>>(entry.Key.Substring(i), RewriteMatches(entry.Value, list));
		}

		private static IEnumerable<DictionaryMatch> RewriteMatches(IEnumerable<DictionaryMatch> matches, IEnumerable<KeyValuePair<string, string>> extraAttributes)
		{
			foreach (DictionaryMatch match in matches)
			{
				match.Attributes = EnumerableHelper.Combine<KeyValuePair<string, string>>(new IEnumerable<KeyValuePair<string, string>>[2] { extraAttributes, match.Attributes });
				yield return match;
			}
		}

		private void CreateReversedDictionary()
		{
			if (reversedreplacements == null)
			{
				reversedreplacements = replacements.ToDictionary((KeyValuePair<string, string> x) => x.Value, (KeyValuePair<string, string> x) => x.Key);
				reversedreplacements[EmptyReplacement] = string.Empty;
			}
		}

		private string GetPrefixFromMetadata(IReadOnlyDictionary<string, string> metadata)
		{
			if (metadata == null)
			{
				ULS.SendTraceTag(3678416u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Expected meta data for matching Secondary Key(s).");
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string secondaryKeyField in secondaryKeyFields)
			{
				string value = null;
				if (!metadata.TryGetValue(secondaryKeyField, out value) || string.IsNullOrEmpty(value))
				{
					stringBuilder.Append(EmptyReplacement);
					continue;
				}
				if (!replacements.TryGetValue(value, out var value2))
				{
					return null;
				}
				stringBuilder.Append(value2);
			}
			return stringBuilder.ToString();
		}
	}

	internal const string SecondaryKeyProperty = "SecondaryKeyPrefixes";

	internal static readonly string EmptyReplacement = new string('\u0001', 1);

	internal static readonly string ResourceName = "SecondaryKeysAsPrefixResource";

	public override Encoder GetEncoder(string keyField, IEnumerable<string> secondaryKeyFields)
	{
		return new SecondaryKeyPrefixEncoder(keyField, secondaryKeyFields);
	}

	public override Decoder GetDecoder(INlpResource properties)
	{
		return new SecondaryKeyPrefixDecoder(properties);
	}

	public Decoder GetDecoder(IList<string> secondaryKeyFields, string concatenatedReplacements)
	{
		return new SecondaryKeyPrefixDecoder(secondaryKeyFields, concatenatedReplacements);
	}
}
