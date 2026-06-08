using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace Microsoft.Office.CompliancePolicy.Classification;

public abstract class ClassificationContext
{
	private uint contextStringLength;

	private IEnumerable<MatchEntryRange> matchRanges;

	private IList<MatchEntry> matchList;

	private bool initialized;

	public virtual string SensitiveType { get; set; }

	public virtual IList<MatchEntry> Matches
	{
		get
		{
			Initialize();
			return matchList;
		}
		set
		{
			matchList = value;
			initialized = true;
		}
	}

	protected ClassificationContext()
	{
		matchRanges = new List<MatchEntryRange>();
		matchList = new List<MatchEntry>();
	}

	protected ClassificationContext(string sensitiveType, uint contextStringLength, IEnumerable<MatchEntryRange> matchRanges)
	{
		if (string.IsNullOrEmpty(sensitiveType))
		{
			throw new ArgumentOutOfRangeException("sensitiveType");
		}
		if (contextStringLength == 0)
		{
			throw new ArgumentOutOfRangeException("contextStringLength");
		}
		if (matchRanges == null)
		{
			throw new ArgumentNullException("matchRanges");
		}
		SensitiveType = sensitiveType;
		this.contextStringLength = contextStringLength;
		this.matchRanges = matchRanges;
		matchList = new List<MatchEntry>();
	}

	public virtual void WriteTo(TextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		Initialize();
		string value = new JavaScriptSerializer().Serialize(this);
		writer.Write(value);
	}

	protected abstract string GetContextString(uint start, uint length);

	private void Initialize()
	{
		if (initialized)
		{
			return;
		}
		matchRanges = matchRanges.OrderBy((MatchEntryRange m) => m.Start).Distinct().ToList();
		matchList.Clear();
		foreach (MatchEntryRange matchRange in matchRanges)
		{
			uint start = matchRange.Start;
			uint length = matchRange.Length;
			int num = (int)(start + ((int)length - contextStringLength >> 1));
			if (num < 0)
			{
				num = 0;
			}
			string contextString = GetContextString((uint)num, contextStringLength);
			if (string.IsNullOrEmpty(contextString))
			{
				continue;
			}
			if (contextString.Length < contextStringLength)
			{
				num = num - (int)contextStringLength + contextString.Length;
				if (num < 0)
				{
					num = 0;
				}
				contextString = GetContextString((uint)num, contextStringLength);
			}
			matchList.Add(new MatchEntry(contextString, new MatchEntryRange((uint)(matchRange.Start - num), length)));
		}
		initialized = true;
	}
}
