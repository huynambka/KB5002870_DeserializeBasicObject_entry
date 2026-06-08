using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Web.Common;

public class ScrubbedPiiTag
{
	public string ScrubbedPii { get; private set; }

	private PiiTag Original { get; set; }

	public PiiType TagType
	{
		get
		{
			if (Original == null)
			{
				return PiiType.Generic;
			}
			return Original.TagType;
		}
	}

	public List<string> ObfuscatedList { get; private set; }

	public ScrubbedPiiTag(string scrubbedData)
	{
		ScrubbedPii = scrubbedData;
	}

	public ScrubbedPiiTag(string scrubbedPii, IEnumerable<string> obfuscatedList)
	{
		ScrubbedPii = scrubbedPii;
		ObfuscatedList = obfuscatedList.ToList();
	}

	public ScrubbedPiiTag(PiiTag original)
	{
		Original = original;
		ScrubbedPii = original.PiiData;
	}

	public ScrubbedPiiTag(PiiTag original, string scrubbedPii)
	{
		Original = original;
		ScrubbedPii = scrubbedPii;
	}

	public ScrubbedPiiTag(PiiTag original, string scrubbedPii, IEnumerable<string> obfuscatedList)
	{
		Original = original;
		ScrubbedPii = scrubbedPii;
		ObfuscatedList = obfuscatedList.ToList();
	}

	public bool IsTagScrubbed()
	{
		if (Original == null || Original.PiiData == null || ScrubbedPii == null)
		{
			return false;
		}
		return !Original.PiiData.Equals(ScrubbedPii);
	}
}
