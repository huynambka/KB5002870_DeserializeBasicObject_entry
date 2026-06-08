using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.SocialData;

internal class SocialRatingsForURLCollection : IEnumerable<SocialRating>, IEnumerable
{
	internal SocialRatingsForURLCollection(Uri uri, SocialRatingManager srm, bool bypassSecurityTrimming = false)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	IEnumerator<SocialRating> IEnumerable<SocialRating>.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
