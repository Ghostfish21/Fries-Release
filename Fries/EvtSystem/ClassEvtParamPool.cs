using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Fries.EvtSystem {
    // TODO 提供相应的 清理类
    public static class ClassEvtParamPoolCleaner {
        private static HashSet<Type> types = new();
        public static void recordType(Type evtType) => types.Add(evtType);
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void clean() {
            types ??= new HashSet<Type>();
            foreach (var type in types) {
                var cacheType = typeof(ClassEvtParamPool<>).MakeGenericType(type);
                var clearMethod = cacheType.GetMethod("clear", BindingFlags.Public | BindingFlags.Static);
                clearMethod?.Invoke(null, null);
            }
            types.Clear();
        }
    }
    
    public static class ClassEvtParamPool<T> where T : new() {
        private static T[] items = new T[4];
        private static int count;

        static ClassEvtParamPool() => ClassEvtParamPoolCleaner.recordType(typeof(T));

        public static void clear() {
            if (items == null) items = new T[4];
            else Array.Clear(items, 0, items.Length);
            count = 0;
        }

        public static T pop() {
            int c = count;
            if (c == 0) return new T();
            count = c - 1;
            return items[c - 1];
        }

        public static void push(T t) {
            T[] arr = items;
            int c = count;
            if (c == arr.Length) {
                Array.Resize(ref arr, c * 2);
                items = arr;
            }
            arr[c] = t;
            count = c + 1;
        }
    }
}