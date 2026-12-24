using System;
using UnityEngine;
namespace TrainingTrack8
{
    public static class SaveCodec
    {
        public static SaveData Decode(string text,float initialVolume)
        {
            if(string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Пустое сохранение.");
            string trimmed=text.Trim();
            if(!trimmed.StartsWith("{") || !trimmed.EndsWith("}")) throw new ArgumentException("Ожидался объект сохранения.");
            SaveHeader header=JsonUtility.FromJson<SaveHeader>(text);
            if(header==null || header.version<1) throw new ArgumentException("Не указана поддерживаемая версия.");
            SaveData candidate;
            if(header.version==1) candidate=MigrateV1(JsonUtility.FromJson<SaveV1>(text),initialVolume);
            else if(header.version==SaveRules.CurrentVersion) candidate=JsonUtility.FromJson<SaveData>(text);
            else throw new ArgumentException("Сохранение создано более новой версией приложения.");
            SaveRules.Validate(candidate); return candidate;
        }
        public static SaveData MigrateV1(SaveV1 old, float initialVolume)
        {
            if (old == null || old.version != 1)
                throw new ArgumentException("Неверная запись версии 1.");

            SaveData data = new SaveData
            {
                version = SaveRules.CurrentVersion,
                unlocked = old.unlocked,
                bestTimes = new float[] { old.bestLevel1, old.bestLevel2 },
                volume = initialVolume,
                effects = true,
                totalFinishes = 0,
                savedUtc = ""
            };

            SaveRules.Validate(data);
            return data;
        }
        public static string Encode(SaveData data)
        { SaveRules.Validate(data); return JsonUtility.ToJson(data,true); }
    }
}
