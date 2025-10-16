using System;
using System.Collections.Generic;
using System.Reflection;
using joymg.EventBus;
using UnityEditor;
using UnityEngine;

namespace joymg.EventBus
{
    public static class EventBusUtil
    {
        public static IReadOnlyList<Type> EventTypes { get; set; }
        public static IReadOnlyList<Type> EventBusTypes { get; set; }

#if UNITY_EDITOR
        public static PlayModeStateChange PlayModeStateChange { get; set; }
        [InitializeOnLoadMethod]
        public static void InitializeEditor()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            PlayModeStateChange = state;
            if (state == PlayModeStateChange.ExitingPlayMode)
            {
                ClearAllBuses();
            }
        }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Initialize()
        {
            EventTypes = PredefinedAssemblyUtil.GetTypes(typeof(IEvent));
            EventBusTypes = InitializeAllBuses();
        }

        private static List<Type> InitializeAllBuses()
        {
            List<Type> eventBusTypes = new List<Type>();
            
            Type typedef = typeof(EventBus<>);
            foreach (Type eventType in EventTypes)
            {
                var busType = typedef.MakeGenericType(eventType);
                eventBusTypes.Add(busType);
                Debug.Log($"Initialize EventBus<{eventType.Name}>");
            }
            
            return eventBusTypes;
        }

        public static void ClearAllBuses()
        {
            Debug.Log($"Clearing All Buses");
            for (int i = 0; i < EventBusTypes.Count; i++)
            {
                Type busType = EventBusTypes[i];
                MethodInfo clearMethod = busType.GetMethod("Clear", BindingFlags.Static | BindingFlags.Public);
                clearMethod.Invoke(null, null);
            }
        }
    }
}