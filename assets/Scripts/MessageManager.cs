using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Mission
{
    public string missionId;
    public List<MissionStep> steps = new();

    private int currentStep = 0;

    public string NextStep()
    {
        if (currentStep >= steps.Count)
            return null;

        string result =
            steps[currentStep].Generate();

        currentStep++;

        return result;
    }
}

[Serializable]
public class MissionStep
{
    public string id;
    public string text;

    public List<Slot> slots = new();

    public string Generate()
    {
        string result = text;

        foreach (var slot in slots)
        {
            string value =
                slot.values[
                    UnityEngine.Random.Range(
                        0,
                        slot.values.Count)];

            result = result.Replace(
                "[" + slot.key + "]",
                value);
        }

        return result;
    }
}

[Serializable]
public class Slot
{
    public string key;
    public List<string> values = new();
}

public class MessageManager : MonoBehaviour
{
    public static MessageManager Instance;

    public Mission mission;

    public MessageDisplay display;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        TextAsset file = Resources.Load<TextAsset>("mission_default");

        mission = Parse(file.text);
    }

    public void Intro()
    {
        display.Add(mission.NextStep());
        display.Add(mission.NextStep());
        display.Add(mission.NextStep());
    }

    public void Step()
    {
        display.Add(mission.NextStep());
        display.Add(mission.NextStep());
    }

    public void Custom(string text)
    {
        // display.Add(text);
    }

    public static Mission Parse(string input)
    {
        Mission mission = new();

        string[] lines =
            input.Split('\n');

        MissionStep currentStep = null;

        foreach (string raw in lines)
        {
            string line = raw.Trim();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (line.StartsWith("MISSION"))
            {
                mission.missionId =
                    line.Substring(7).Trim();
            }
            else if (line.StartsWith("#"))
            {
                currentStep = new MissionStep();

                currentStep.id =
                    line.Substring(1).Trim();

                mission.steps.Add(currentStep);
            }
            else if (line.Contains(":"))
            {
                string[] parts =
                    line.Split(':', 2);

                Slot slot = new();

                slot.key =
                    parts[0].Trim();

                string[] values =
                    parts[1].Split('/');

                foreach (string value in values)
                {
                    slot.values.Add(value.Trim());
                }

                currentStep.slots.Add(slot);
            }
            else
            {
                currentStep.text = line;
            }
        }

        return mission;
    }
}