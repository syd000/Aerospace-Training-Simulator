using System;

[Serializable]
public class AircraftData
{
    public float airspeed;
    public float altitude;
    public float heading;

    public float pitch;
    public float bank;

    public float turnRate;
    public float slip;

    public float verticalSpeed;
}

[Serializable]
public class InstrumentQuestion
{
    public string question;
    public string[] answers;
    public int correctIndex;
    public string explanation;
}