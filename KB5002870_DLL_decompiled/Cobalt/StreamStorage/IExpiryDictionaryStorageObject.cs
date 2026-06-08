using System;
using System.Collections;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.StreamStorage;

public interface IExpiryDictionaryStorageObject : IStorageObject, ISortedDictionary<BinaryId, ExpiryDictionaryValue>, IDictionary<BinaryId, ExpiryDictionaryValue>, ICollection<KeyValuePair<BinaryId, ExpiryDictionaryValue>>, IEnumerable<KeyValuePair<BinaryId, ExpiryDictionaryValue>>, IEnumerable
{
	IEnumerable<KeyValuePair<BinaryId, ExpiryDictionaryValue>> TimeOrder { get; }

	void Purge(DateTime removeIfOlder);

	IEnumerable<ExpiryDictionaryValue> GetValuesAfter(DateTime dateTime);

	IEnumerable<ExpiryDictionaryValue> GetValuesBefore(DateTime dateTime);
}
