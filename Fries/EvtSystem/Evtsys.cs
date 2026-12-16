using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using Fries.Inspector;
using UnityEngine;


namespace Fries.EvtSystem {
    [Serializable]
    public class EvtInfo {
        public Type insertedClass;
        public string eventName;
        public Type[] argsTypes;
        public List<EvtListenerInfo> listeners;

        public ReadonlyEvtInfo toReadonly() {
            return new ReadonlyEvtInfo(insertedClass, eventName, argsTypes, listeners);
        }
    }

    public readonly struct ReadonlyEvtInfo {
        public readonly Type insertedClass;
        public readonly string eventName;
        public readonly IReadOnlyList<Type> argsTypes;
        public readonly IReadOnlyList<EvtListenerInfo> listeners;
        
        public ReadonlyEvtInfo(Type insertedClass, string eventName, Type[] argsTypes, List<EvtListenerInfo> listeners) {
            this.insertedClass = insertedClass;
            this.eventName = eventName;
            this.argsTypes = argsTypes;
            this.listeners = listeners;
        }
    }

    public static class Evt {
        private static readonly List<Action> metaResets = new();
        private static void registerMetaReset(Action reset) => metaResets.Add(reset);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void resetMetas() {
            foreach (Action reset in metaResets) reset();
        }

        private static class EventMeta<T> {
            // ReSharper disable once StaticFieldInGenericType
            public static readonly string eventName;
            // ReSharper disable once StaticFieldInGenericType
            public static readonly Type declaringType;
            private static Evtsys.EvtSlot slot;
            private static Evtsys owner;

            static EventMeta() {
                eventName = typeof(T).Name;
                declaringType = typeof(T).DeclaringType ?? typeof(GlobalEvt);
                registerMetaReset(() => { slot = null; owner = null; });
            }

            public static Evtsys.EvtSlot resolve(Evtsys inst) {
                Evtsys.mainThreadAssert();
                if (ReferenceEquals(owner, inst)) return slot;
                Evtsys.EvtSlot resolved = inst.resolveSlot(declaringType, eventName);
                if (resolved != null) { slot = resolved; owner = inst; }
                return resolved;
            }
        }

        public static void Trigger<E>(params object[] objects) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);
            inst.triggerSlot(slot, objects, objects.Length);
        }

        public static void TriggerNonAlloc<E>(E evt) where E : class {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);
            inst.triggerSlotRef(slot, evt);
        }

        public static void TriggerNonAlloc<E>() {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);
            
            object[] buffer = inst.rentBuffer(0);
            inst.triggerSlotNonAlloc(slot, buffer, 0);
        }

        public static void TriggerNonAlloc<E>(object arg0) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);
            
            object[] buffer = inst.rentBuffer(1);
            buffer[0] = arg0;
            inst.triggerSlotNonAlloc(slot, buffer, 1);
        }

        public static void TriggerNonAlloc<E>(object arg0, object arg1) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);
            
            object[] buffer = inst.rentBuffer(2);
            buffer[0] = arg0;
            buffer[1] = arg1;
            inst.triggerSlotNonAlloc(slot, buffer, 2);
        }
        
        public static void TriggerNonAlloc<E>(object arg0, object arg1, object arg2) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);
            
            object[] buffer = inst.rentBuffer(3);
            buffer[0] = arg0;
            buffer[1] = arg1;
            buffer[2] = arg2;
            inst.triggerSlotNonAlloc(slot, buffer, 3);
        }
        
        public static void TriggerNonAlloc<E>(object arg0, object arg1, object arg2, object arg3) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);

            object[] buffer = inst.rentBuffer(4);
            buffer[0] = arg0;
            buffer[1] = arg1;
            buffer[2] = arg2;
            buffer[3] = arg3;
            inst.triggerSlotNonAlloc(slot, buffer, 4);
        }
        
        public static void TriggerNonAlloc<E>(object arg0, object arg1, object arg2, object arg3, object arg4) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);
            
            object[] buffer = inst.rentBuffer(5);
            buffer[0] = arg0;
            buffer[1] = arg1;
            buffer[2] = arg2;
            buffer[3] = arg3;
            buffer[4] = arg4;
            inst.triggerSlotNonAlloc(slot, buffer, 5);
        }

        public static void TriggerNonAlloc<E>(object arg0, object arg1, object arg2, object arg3, object arg4, object arg5) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);

            object[] buffer = inst.rentBuffer(6);
            buffer[0] = arg0;
            buffer[1] = arg1;
            buffer[2] = arg2;
            buffer[3] = arg3;
            buffer[4] = arg4;
            buffer[5] = arg5;
            inst.triggerSlotNonAlloc(slot, buffer, 6);
        }

        public static void TriggerNonAlloc<E>(object arg0, object arg1, object arg2, object arg3, object arg4, object arg5, object arg6) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);
            
            object[] buffer = inst.rentBuffer(7);
            buffer[0] = arg0;
            buffer[1] = arg1;
            buffer[2] = arg2;
            buffer[3] = arg3;
            buffer[4] = arg4;
            buffer[5] = arg5;
            buffer[6] = arg6;
            inst.triggerSlotNonAlloc(slot, buffer, 7);
        }

        public static void TriggerNonAlloc<E>(object arg0, object arg1, object arg2, object arg3, object arg4, object arg5, object arg6, object arg7) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);

            object[] buffer = inst.rentBuffer(8);
            buffer[0] = arg0;
            buffer[1] = arg1;
            buffer[2] = arg2;
            buffer[3] = arg3;
            buffer[4] = arg4;
            buffer[5] = arg5;
            buffer[6] = arg6;
            buffer[7] = arg7;
            inst.triggerSlotNonAlloc(slot, buffer, 8);
        }
        
        public static void TriggerNonAlloc<E>(object arg0, object arg1, object arg2, object arg3, object arg4, object arg5, object arg6, object arg7, object arg8) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);

            object[] buffer = inst.rentBuffer(9);
            buffer[0] = arg0;
            buffer[1] = arg1;
            buffer[2] = arg2;
            buffer[3] = arg3;
            buffer[4] = arg4;
            buffer[5] = arg5;
            buffer[6] = arg6;
            buffer[7] = arg7;
            buffer[8] = arg8;
            inst.triggerSlotNonAlloc(slot, buffer, 9);
        }
        
        public static void TriggerNonAlloc<E>(object arg0, object arg1, object arg2, object arg3, object arg4, object arg5, object arg6, object arg7, object arg8, object arg9) {
            Evtsys inst = Evtsys.inst;
            Evtsys.EvtSlot slot = EventMeta<E>.resolve(inst);
            
            object[] buffer = inst.rentBuffer(10);
            buffer[0] = arg0;
            buffer[1] = arg1;
            buffer[2] = arg2;
            buffer[3] = arg3;
            buffer[4] = arg4;
            buffer[5] = arg5;
            buffer[6] = arg6;
            buffer[7] = arg7;
            buffer[8] = arg8;
            buffer[9] = arg9;
            inst.triggerSlotNonAlloc(slot, buffer, 10);
        }
    }
    
    [DefaultExecutionOrder(-10000)]
    public class Evtsys : MonoBehaviour {
        
        private static int mainThreadId;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize() => mainThreadId = Thread.CurrentThread.ManagedThreadId;

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        [System.Diagnostics.Conditional("FRIES_EVTSYS_VALIDATE")]
        internal static void mainThreadAssert() {
            if (mainThreadId == Thread.CurrentThread.ManagedThreadId) return;
            throw new InvalidOperationException("Event system can only be used on the main thread!");
        }

        private static Evtsys ies;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void reset1() => ies = null;
        public static Evtsys inst => ies;
        
        // 事件参数类型列表 - 事件声明类 -> 事件名 -> 参数类型列表
        private Dictionary<Type, Dictionary<string, Type[]>> eventParamList = new();
        // 存储事件信息 - 事件完整路径名 -> 事件信息
        private Dictionary<EventKey, EvtInfo> eventInfoDict = new();
        // 所有事件的列表
        public List<EvtInfo> events = new();

        private void declareEvent(Type type, string eventName, Type[] parameters = null) {
            mainThreadAssert();
            
            if (type.IsGenericTypeDefinition || type.ContainsGenericParameters) {
                Debug.LogError($"Event {eventName} should not be declared by a generic struct!");
                return;
            }
            
            // 记录该事件 的参数类型列表
            if (!eventParamList.ContainsKey(type)) eventParamList[type] = new();
            eventParamList[type][eventName] = parameters.Nullable();
            
            // 将 Attribute 的数据转存入 本类的缓存 中
            var insertionEventInfo = new EvtInfo {
                insertedClass = type,
                eventName = eventName,
                argsTypes = parameters.Nullable(),
                listeners = new List<EvtListenerInfo>()
            };
            eventInfoDict[new EventKey(type, eventName)] = insertionEventInfo;
            
            // 注册事件
            events.Add(insertionEventInfo);
        }

        private Type[] getTypes(MulticastDelegate delegatee) {
            Type delegateType = delegatee.GetType();
            MethodInfo invokeMethod = delegateType.GetMethod("Invoke");
            if (invokeMethod == null) return null;
            Type[] parameterTypes = invokeMethod
                .GetParameters()
                .Select(p => p.ParameterType)
                .ToArray();
            return parameterTypes;
        }

        private Dictionary<Type, Dictionary<string, SortedDictionary<EvtListenerInfo, MulticastDelegate>>> typeEvent = new();

        private void registerListener(Type type, string eventName, string listenerName, float priority, MulticastDelegate listener, bool canBeExternallyCancelled, Func<string, bool> isFriendlyAssembly) {
            mainThreadAssert();
            
            if (!listener.Method.IsStatic) {
                Debug.LogError($"Event listener {listenerName} must be a static method!");
                return;
            }
            
            // 检查该类是否声明过任何事件。如果没有的话爆出错误
            if (!eventParamList.ContainsKey(type)) {
                Debug.LogError($"Given Type {type} has no available events!");
                return;
            }

            // 检查该类是否声明过该事件。如果没有的话爆出错误
            if (!eventParamList[type].ContainsKey(eventName)) {
                Debug.LogError($"Given Type {type} has no event called {eventName}!");
                return;
            }

            // 检查该事件监听器的参数是否和注册中留下的记录一致。如果不一致的话爆出错误
            Type[] types = getTypes(listener);
            if (types.Length != eventParamList[type][eventName].Length) {
                Debug.LogError(
                    $"Event {eventName} of type {type} has {eventParamList[type][eventName].Length} parameters, but the listener has {types.Length} parameters!");
                return;
            }
            
            // 检查该事件监听器的参数是否和注册中留下的记录一致。如果不一致的话爆出错误
            for (int i = 0; i < types.Length; i++) {
                if (eventParamList[type][eventName][i] == null) {
                    Debug.LogError($"Event {eventName} of type {type} has Null (Type) parameter {i}");
                    return;
                }
                if (types[i] == null) {
                    Debug.LogError($"Argument of Event {eventName} of type {type} has Null parameter {i}");
                    return;
                }

                if (eventParamList[type][eventName][i] == null || types[i].IsAssignableFrom(eventParamList[type][eventName][i])) continue;
                Debug.LogError(
                    $"Event {eventName} of type {type} has parameter {i} of type {eventParamList[type][eventName][i]}, but the listener has parameter {i} of type {types[i]}!");
                return;
            }

            // 创建对应缓存目录
            if (!typeEvent.ContainsKey(type))
                typeEvent[type] = new();
            if (!typeEvent[type].ContainsKey(eventName))
                typeEvent[type][eventName] = new(new ListenerComparer());
            
            // 检查是否该监听器已经被注册。这需要相同的类有相同名字和相同参数的监听器被注册两次。
            // 如果发生这样的情况则抛出异常。通常这是由于用户错误的调用内部方法导致的
            var listenerInfo = new EvtListenerInfo(type, listenerName, priority, canBeExternallyCancelled, isFriendlyAssembly);
            if (typeEvent[type][eventName].ContainsKey(listenerInfo))
                throw new ArgumentException(
                    $"Event {eventName} of type {type} already has a listener called {listenerName} with priority {priority}!");
            
            // 记录该监听器
            typeEvent[type][eventName][listenerInfo] = listener;
            
            eventInfoDict[new EventKey(type, eventName)].listeners.Add(listenerInfo);
            listenerListVersion++;
        }

        # region EventKey 实现
        private readonly struct EventKey : IEquatable<EventKey> {
            private readonly Type type;
            private readonly string name;
            public EventKey(Type type, string name) {
                this.type = type;
                this.name = name;
            }
            public bool Equals(EventKey other) => type == other.type && name == other.name;
            public override bool Equals(object obj) => obj is EventKey other && Equals(other);
            public override int GetHashCode() => HashCode.Combine(type, name);
        }
        # endregion

        private static Action<object[]> createInvoker(MulticastDelegate listener, Type[] parameterTypes) {
            if (!listener.Method.IsStatic) return null;

            var argsParam = Expression.Parameter(typeof(object[]), "args");
            var methodParameters = parameterTypes
                .Select((type, index) =>
                    Expression.Convert(Expression.ArrayIndex(argsParam, Expression.Constant(index)), type)
                ).Cast<Expression>().ToArray();

            Expression body = Expression.Call(listener.Method, methodParameters);
            return Expression.Lambda<Action<object[]>>(body, argsParam).Compile();
        }
        
        internal sealed class EvtSlot {
            internal readonly Type declaringType;
            internal readonly string eventName;
            internal readonly Type[] expectedParams;
            internal readonly SortedDictionary<EvtListenerInfo, MulticastDelegate> listeners;
            internal readonly Dictionary<EvtListenerInfo, Action<object[]>> runnables = new();
            internal readonly Stack<EvtHandle> handlePool = new();
            internal readonly ReadonlyEvtInfo readonlyInfo;

            internal EvtListenerInfo[] flatInfos;
            internal MulticastDelegate[] flatListeners;
            internal Action<object[]>[] flatRunnables;
            internal int builtVersion = -1;

            internal object typedRunnables;

            internal EvtSlot(Type declaringType, string eventName, Type[] expectedParams,
                SortedDictionary<EvtListenerInfo, MulticastDelegate> listeners, ReadonlyEvtInfo readonlyInfo) {
                this.declaringType = declaringType;
                this.eventName = eventName;
                this.expectedParams = expectedParams;
                this.listeners = listeners;
                this.readonlyInfo = readonlyInfo;
            }
        }

        private readonly Dictionary<EventKey, EvtSlot> slotCache = new();

        internal EvtSlot resolveSlot(Type type, string eventName) {
            mainThreadAssert();

            EventKey key = new(type, eventName);
            if (slotCache.TryGetValue(key, out EvtSlot cached)) return cached;

            if (!eventParamList.TryGetValue(type, out var declaredEvents)) {
                Debug.LogError($"Given Type {type} has no available events!");
                return null;
            }
            if (!declaredEvents.TryGetValue(eventName, out Type[] expectedParams)) {
                Debug.LogError($"Given Type {type} has no event called {eventName}!");
                return null;
            }

            if (!typeEvent.TryGetValue(type, out var listenersByEvent)) {
                listenersByEvent = new Dictionary<string, SortedDictionary<EvtListenerInfo, MulticastDelegate>>();
                typeEvent[type] = listenersByEvent;
            }
            if (!listenersByEvent.TryGetValue(eventName, out var listeners)) {
                listeners = new SortedDictionary<EvtListenerInfo, MulticastDelegate>(new ListenerComparer());
                listenersByEvent[eventName] = listeners;
            }

            EvtSlot slot = new EvtSlot(type, eventName, expectedParams, listeners, eventInfoDict[key].toReadonly());
            slotCache[key] = slot;
            rebuildSlotFlat(slot);
            return slot;
        }

        private int listenerListVersion;

        private void rebuildSlotFlat(EvtSlot slot) {
            int count = slot.listeners.Count;
            var infos = new EvtListenerInfo[count];
            var flatListeners = new MulticastDelegate[count];
            var runnables = new Action<object[]>[count];
            int i = 0;
            foreach (var kvp in slot.listeners) {
                infos[i] = kvp.Key;
                flatListeners[i] = kvp.Value;
                slot.runnables.TryGetValue(kvp.Key, out runnables[i]);
                i++;
            }
            slot.flatInfos = infos;
            slot.flatListeners = flatListeners;
            slot.flatRunnables = runnables;
            slot.typedRunnables = null;
            slot.builtVersion = listenerListVersion;
        }

        private static Action<object[]> getRunnable(EvtSlot slot, EvtListenerInfo info, MulticastDelegate listener) {
            
            if (slot.runnables.TryGetValue(info, out Action<object[]> runnable)) return runnable;
            if (!listener.Method.IsStatic) throw new ArgumentException("Only static methods are supported!");

            Action<object[]> runnable1 = createInvoker(listener, slot.expectedParams);
            slot.runnables[info] = runnable1;
            return runnable1;
        }

        private static EvtSlot[] frameSlots = new EvtSlot[16];
        private static EvtHandle[] frameHandles = new EvtHandle[16];
        private static int frameDepth;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void reset() {
            frameSlots = new EvtSlot[16];
            frameHandles = new EvtHandle[16];
            frameDepth = 0;
        }

        public static EvtHandle evtHandle {
            get {
                int d = frameDepth;
                if (d == 0) return null;
                EvtHandle h = frameHandles[d];
                if (h != null) return h;

                EvtSlot slot = frameSlots[d];
                Stack<EvtHandle> handlePool = slot.handlePool;
                if (handlePool.Count > 0) {
                    h = handlePool.Pop();
                    h.reset();
                }
                else h = new EvtHandle(slot.readonlyInfo);
                frameHandles[d] = h;
                return h;
            }
        }

        private static int pushFrame(EvtSlot slot) {
            int d = frameDepth + 1;
            if (d == frameSlots.Length) {
                Array.Resize(ref frameSlots, d * 2);
                Array.Resize(ref frameHandles, d * 2);
            }
            frameSlots[d] = slot;
            frameDepth = d;
            return d;
        }

        private static void popFrame(int depth, EvtSlot slot) {
            EvtHandle h = frameHandles[depth];
            if (h != null) {
                slot.handlePool.Push(h);
                frameHandles[depth] = null;
            }
            frameDepth = depth - 1;
        }

        private readonly object[] empty = Array.Empty<object>();
        private readonly Dictionary<int, List<object[]>> bufferPool = new();
        internal object[] rentBuffer(int paramCount) {
            if (paramCount == 0) return empty;
            
            int size = 2;
            while (size < paramCount) size *= 2;
            
            if (!bufferPool.TryGetValue(size, out var buffers)) {
                buffers = new List<object[]>();
                bufferPool[size] = buffers;
            }
            
            if (buffers.Count == 0) return new object[size];

            object[] buffer = buffers[^1];
            buffers.RemoveAt(buffers.Count - 1);
            return buffer;
        }

        private void returnBuffer(object[] buffer, bool clear = true, int paramCount = -1) {
            if (buffer is { Length: 0 }) return;
            
            if (buffer == null || !bufferPool.TryGetValue(buffer.Length, out var list)) {
                Debug.LogError("Given buffer is null or not borrow from the buffer pool!");
                return;
            }
            
            if (clear) {
                int length = buffer.Length;
                if (paramCount > 0) length = Math.Min(paramCount, buffer.Length);
                Array.Clear(buffer, 0, length);
            }
            
            list.Add(buffer);
        }
        
        internal void triggerListenerNonAlloc(Type type, string eventName, object[] buffer, int argCount) {
            try {
                EvtSlot slot = resolveSlot(type, eventName);
                if (slot != null) internalTrigger(slot, buffer, argCount);
            }
            finally { returnBuffer(buffer, true, argCount); }
        }

        internal void triggerListener(Type type, string eventName, params object[] objects) {
            EvtSlot slot = resolveSlot(type, eventName);
            if (slot != null) internalTrigger(slot, objects, objects.Length);
        }

        internal void triggerSlot(EvtSlot slot, object[] parameters, int length) {
            if (slot == null) return;
            internalTrigger(slot, parameters, length);
        }

        internal void triggerSlotNonAlloc(EvtSlot slot, object[] buffer, int argCount) {
            try { if (slot != null) internalTrigger(slot, buffer, argCount); }
            finally { returnBuffer(buffer, true, argCount); }
        }

        internal void triggerSlotRef<E>(EvtSlot slot, E evt) where E : class {
            if (slot == null) return;
#if UNITY_EDITOR || DEVELOPMENT_BUILD || FRIES_EVTSYS_VALIDATE
            Type[] expectedParams = slot.expectedParams;
            if (expectedParams.Length != 1 || expectedParams[0] != typeof(E)) {
                Debug.LogError(
                    $"Event {slot.eventName} of type {slot.declaringType} is not a class-form event whose single " +
                    $"parameter is {typeof(E)}; the strongly-typed TriggerNonAlloc overload only serves class declarers!");
                return;
            }
            if (evt == null) {
                Debug.LogError($"Event {slot.eventName} received a null event instance!");
                return;
            }
#endif

            if (slot.builtVersion != listenerListVersion) rebuildSlotFlat(slot);
            if (!(slot.typedRunnables is Action<E>[] typed)) typed = buildTypedRunnables<E>(slot);

            int depth = pushFrame(slot);
            try {
                EvtListenerInfo[] infos = slot.flatInfos;
                for (int i = 0; i < typed.Length; i++) {
                    try {
                        EvtHandle h = frameHandles[depth];
                        if (h != null) {
                            h.nextListener = infos[i];
                            if (!h.shouldProcess()) continue;
                        }
                        typed[i](evt);
                    }
                    catch (Exception e) {
                        Debug.LogError($"Catch error in one of the Event Listener: {e}");
                    }
                }
            }
            finally { popFrame(depth, slot); }
        }

        private static Action<E>[] buildTypedRunnables<E>(EvtSlot slot) where E : class {
            MulticastDelegate[] flatListeners = slot.flatListeners;
            var typed = new Action<E>[flatListeners.Length];
            for (int i = 0; i < typed.Length; i++) {
                if (flatListeners[i] is Action<E> direct) typed[i] = direct;
                else typed[i] = compileTypedInvoker<E>(flatListeners[i]);
            }
            slot.typedRunnables = typed;
            return typed;
        }

        private static Action<E> compileTypedInvoker<E>(MulticastDelegate listener) where E : class {
            var evtParam = Expression.Parameter(typeof(E), "evt");
            Type listenerParamType = listener.Method.GetParameters()[0].ParameterType;
            Expression body = Expression.Call(listener.Method, Expression.Convert(evtParam, listenerParamType));
            return Expression.Lambda<Action<E>>(body, evtParam).Compile();
        }

        
        private void internalTrigger(EvtSlot slot, object[] parameters, int length) {
#if UNITY_EDITOR || DEVELOPMENT_BUILD || FRIES_EVTSYS_VALIDATE
            Type[] expectedParams = slot.expectedParams;
            if (length != expectedParams.Length) {
                Debug.LogError(
                    $"Event {slot.eventName} of type {slot.declaringType} expects {expectedParams.Length} parameters, " +
                    $"but received {length}!"
                );
                return;
            }

            for (int i = 0; i < length; i++) {
                var arg = parameters[i];
                var expected = expectedParams[i];
                if (arg == null) {
                    if (!expected.IsValueType || Nullable.GetUnderlyingType(expected) != null) continue;
                    Debug.LogError($"Event {slot.eventName} parameter {i} is Non-nullable Type {expected} but received null!");
                    return;
                }
                if (!expected.IsInstanceOfType(arg)) {
                    Debug.LogError(
                        $"Event {slot.eventName} parameter {i} expects {expected}, " +
                        $"but got {arg.GetType()}!"
                    );
                    return;
                }
            }
#endif

            if (slot.builtVersion != listenerListVersion) rebuildSlotFlat(slot);

            int depth = pushFrame(slot);
            try {
                EvtListenerInfo[] infos = slot.flatInfos;
                MulticastDelegate[] flatListeners = slot.flatListeners;
                Action<object[]>[] runnables = slot.flatRunnables;
                for (int i = 0; i < infos.Length; i++) {
                    try {
                        EvtHandle h = frameHandles[depth];
                        if (h != null) {
                            h.nextListener = infos[i];
                            if (!h.shouldProcess()) continue;
                        }
                        Action<object[]> runnable = runnables[i];
                        if (runnable == null) runnables[i] = runnable = getRunnable(slot, infos[i], flatListeners[i]);
                        runnable.Invoke(parameters);
                    }
                    catch (Exception e) {
                        Debug.LogError($"Catch error in one of the Event Listener: {e}");
                    }
                }
            }
            finally { popFrame(depth, slot); }
        }

        private void Awake() {
            if (ies) {
                Destroy(gameObject);
                return;
            }

            ies = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            
            EvtInitializer.createAllEvents(registerEventByType);
            EvtInitializer.createAllListeners(registerListenerByDelegate, registerListenerByReflection);
            
            Evt.TriggerNonAlloc<Events.OnEvtsysLoaded>();
        }

        private void registerEventByType(Type type, Type[] fieldTypes) {
            try {
                declareEvent(type.DeclaringType ?? typeof(GlobalEvt), type.Name, fieldTypes);
            } catch (Exception e) {
                Debug.LogError($"Error when declaring event {type.FullName}: {e}");
            }
        }

        private void registerListenerByReflection(MethodInfo mi) {
            EvtListener attr = (EvtListener)mi.GetCustomAttribute(typeof(EvtListener));
            if (mi.DeclaringType == null) {
                Debug.LogError($"Method {mi.Name} is not declared in a class!");
                return;
            }

            Assembly assembly = mi.DeclaringType.Assembly;
            string fullName = assembly.FullName + "::" + mi.DeclaringType.FullName + "::" + mi.Name;
            try {
                registerListener(attr.type.DeclaringType ?? typeof(GlobalEvt), attr.type.Name, fullName,
                    attr.priority, (MulticastDelegate)mi.toDelegate(),
                    attr.canBeExternallyCancelled, attr.isFriendlyAssembly);
            }
            catch (Exception e) {
                Debug.LogError(
                    $"Catch error, check whether you have the valid method signature: void (any) for listener {fullName} \n {e}");
            }
        }
        
        private void registerListenerByDelegate(string methodName, Type listnerDeclaringType, EvtListener attr, Delegate method) {
            if (listnerDeclaringType == null) {
                Debug.LogError($"Method {methodName} is not declared in a class!");
                return;
            }

            Assembly assembly = listnerDeclaringType.Assembly;
            string fullName = assembly.FullName + "::" + listnerDeclaringType.FullName + "::" + methodName;
            try {
                registerListener(attr.type.DeclaringType ?? typeof(GlobalEvt), attr.type.Name, fullName,
                    attr.priority, (MulticastDelegate)method, attr.canBeExternallyCancelled, attr.isFriendlyAssembly);
            }
            catch (Exception e) {
                Debug.LogError(
                    $"Catch error, check whether you have the valid method signature: void (any) for listener {fullName} \n {e}");
            }
        }
    }
}