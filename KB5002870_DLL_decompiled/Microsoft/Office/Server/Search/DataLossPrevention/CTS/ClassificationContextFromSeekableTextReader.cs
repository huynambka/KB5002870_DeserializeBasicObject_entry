using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Office.CompliancePolicy.Classification;

namespace Microsoft.Office.Server.Search.DataLossPrevention.CTS;

public class ClassificationContextFromSeekableTextReader : ClassificationContext
{
	private SeekableTextReader reader;

	public ClassificationContextFromSeekableTextReader(string sensitiveType, SeekableTextReader reader, uint contextStringLength, IEnumerable<MatchEntryRange> matchRanges)
		: base(sensitiveType, contextStringLength, matchRanges)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		this.reader = reader;
	}

	protected override string GetContextString(uint start, uint length)
	{
		reader.Reset();
		reader.Seek((long)start);
		char[] array = new char[length];
		int num = ((TextReader)(object)reader).Read(array, 0, (int)length);
		if (num > 0)
		{
			return new string(array, 0, num);
		}
		return null;
	}
}
