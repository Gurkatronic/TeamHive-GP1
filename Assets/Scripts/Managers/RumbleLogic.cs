using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public enum RumbleLevel {
    Low,
    Medium,
    High
}

public enum RumbleType {
    Shock,
    Strange,
    Punch,
    Nudge,
    Off
}

public enum RumbleMode {
    Left,
    Right,
    Both
}


public class RumbleLogic : MonoBehaviour
{
    
    [Serializable]
    public class RumbleInfo {
        [HideInInspector] public string name;
        public float maxTime;

        public float leftFrequency;
        public float rightFrequency;
        public AnimationCurve rumbleCurve;
    }

    [SerializeField] public Dictionary<RumbleType, RumbleInfo> rumbles;

    public Coroutine StartRumble(RumbleLevel level, RumbleType type, Gamepad gamepad, RumbleMode mode = RumbleMode.Both) {
        if(!rumbles.ContainsKey(type)) {
            return null;
        }

        return StartCoroutine(RumbleAction(GetPower(level), rumbles[type], mode, gamepad));
    }

    float GetPower(RumbleLevel level) {
        return (level) switch {
            RumbleLevel.Low => 0.2f,
            RumbleLevel.Medium => 0.5f,
            RumbleLevel.High => 1f,
            _ => 0f
        };
    }

    IEnumerator RumbleAction(float str, RumbleInfo rumbleInfo, RumbleMode mode, Gamepad gamepad) {
        float motorFreqUpdate = 0.033f;
        float currentTime = 0;
        float nextUpdateTime = 0;

        float leftFreq          = rumbleInfo.leftFrequency;
        float rightFreq         = rumbleInfo.rightFrequency;
        float maxTime           = rumbleInfo.maxTime;
        AnimationCurve curve    = rumbleInfo.rumbleCurve;

        while(currentTime < maxTime) {
            currentTime += Time.deltaTime;
            if (currentTime > nextUpdateTime) {
                nextUpdateTime = currentTime + motorFreqUpdate;
                float normalizedTime = currentTime / maxTime;
                (float left, float right) = SetFreqValues(leftFreq, rightFreq, mode, normalizedTime, curve, str);

                gamepad.SetMotorSpeeds(left, right);
            }
            yield return null;
        }

        int ensureClose = 3;
        for(int i = 0; i < ensureClose; i++) { //it sometimes misses to recieve the stop command forcing it here
            gamepad.SetMotorSpeeds(0, 0);
            gamepad.ResetHaptics();
            yield return null;
        }
        
        yield return null;
    }

    (float, float) SetFreqValues(float left, float right, RumbleMode mode, float normalizedTime, AnimationCurve curve, float str) {
        switch(mode) {
            case RumbleMode.Left:
                right = 0; //Set the values to zero so they will multiply out to nothing
                break;
            case RumbleMode.Right:
                left = 0;
                break;
        }

        float curveValue = curve.Evaluate(normalizedTime) * str;

        right *= curveValue;
        left *= curveValue;

        return (left, right);
    }

    private void OnApplicationQuit() {
        InputSystem.ResetHaptics();
    }

    private void OnApplicationFocus(bool focus) {
        if (!focus)
            InputSystem.ResetHaptics();
    }
}
