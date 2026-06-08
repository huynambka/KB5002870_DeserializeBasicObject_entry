using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.SocialData;

internal class SocialRatingsForURLEnumerator : IEnumerator<SocialRating>, IDisposable, IEnumerator
{
	SocialRating IEnumerator<SocialRating>.Current
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	object IEnumerator.Current
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SocialRatingsForURLEnumerator(Uri url, SocialRatingManager srm, bool bypassSecurityTrimming = false)
	{
	}

	bool IEnumerator.MoveNext()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	void IEnumerator.Reset()
	{
	}

	void IDisposable.Dispose()
	{
	}
}
