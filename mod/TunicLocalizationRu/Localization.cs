using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace TunicLocalizationRu;


// ============================================================================
// LocalizedAsset
// ============================================================================

public class LocalizedAsset(string text, TextLayoutStyle style, bool useTypewriter = false)
{
    public string[] Pages { get; set; } = ProcessTextToPages(text);
    public TextLayoutStyle Style { get; set; } = style;
    public bool UseTypewriter { get; set; } = useTypewriter;

    private static string[] ProcessTextToPages(string text)
    {
        if (string.IsNullOrEmpty(text)) return [];

        string[] lines = text.Split(["\n---\n", "---"], StringSplitOptions.None);

        for (int i = 0; i < lines.Length; i++)
        {
            lines[i] = lines[i].Trim();
        }

        return lines;
    }
}

// ============================================================================
// TranslationRegistry
// ============================================================================

public static class TranslationRegistry
{
    private static readonly Dictionary<string, LocalizedAsset> KeyedElements = new(StringComparer.OrdinalIgnoreCase)
    {
        // UI Menu
        { "nahp tIm", new LocalizedAsset("Время вздремнуть", new(FontStyle.Bold, Color.white, 26, 800f, 60f, TextAnchor.MiddleCenter, HorizontalWrapMode.Wrap)) },
                   
        // UI Messages
        { "nawt Enuhf [money]...", new LocalizedAsset("Недостаточно [money]...", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "[key] too |house key__0|", new LocalizedAsset("[key] от старого дома", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        
        // UI Questions
        { "risk ahn awfuri^ too #E Ar?", new LocalizedAsset("Сделать подношение?", new(FontStyle.Bold, Color.white, 16, 400f, 60f, TextAnchor.UpperCenter, HorizontalWrapMode.Wrap)) },
        { "tAk pAj?", new LocalizedAsset("Взять страницу?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "tAk #is?", new LocalizedAsset("Взять предмет?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "tAk lIt?", new LocalizedAsset("Взять источник света?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "tAk strAnj dEvIs?", new LocalizedAsset("Взять странное устройство?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "tAk kE?", new LocalizedAsset("Взять ключ?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "tAk $Eld?", new LocalizedAsset("Взять щит?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "yooz kE?", new LocalizedAsset("Использовать ключ?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "lIt #uh kahndoul?", new LocalizedAsset("Зажечь свечу?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "tAk [sword]?", new LocalizedAsset("Взять [sword]?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "<#FFCCCC>[death][death][death]      tAk [hexagram]?      [death][death][death]", new LocalizedAsset("<color=#FFCCCC>[death][death][death]      Взять [hexagram]?      [death][death][death]</color>", new(FontStyle.Normal, Color.white, 40, 800f, 200f, TextAnchor.UpperCenter, HorizontalWrapMode.Wrap)) },
        { "<#FF0000>[death]  dAnjur. doo nawt Opehn.  [death]<#FFFFFF>\n<#FFFFFF>yooz kE?",new LocalizedAsset("<color=#FF0000>[death] ОПАСНО! НЕ ОТКРЫВАТЬ! [death]</color>\n<color=#FFFFFF>Использовать ключ?</color>", new(FontStyle.Normal, Color.white, 40, 800f, 200f, TextAnchor.UpperCenter, HorizontalWrapMode.Wrap)) },

        // UI Confirmations
        { "fownd ahn Itehm!", new LocalizedAsset("Найден предмет!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },
        { "yoo fownd uh flahsk!", new LocalizedAsset("Ты нашёл фляжку!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },
        { "yoo fownd uh lIt!", new LocalizedAsset("Ты нашёл источник света!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },
        { "uh $Eld! fInuhlE!", new LocalizedAsset("Щит! Наконец-то!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },
        { "uh guhn!?", new LocalizedAsset("Пистолет?!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },
        { "its hRd too brE#...", new LocalizedAsset("Трудно дышать...", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },
        { "ehg!", new LocalizedAsset("ЯЙЦО!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },
        { "kawngrahJoulA$uhnz!", new LocalizedAsset("Мои поздравления!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },

        // Signs
        { "nO sOlz rEturnd...", new LocalizedAsset("Ни единой души...", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "juhst uh wehl?", new LocalizedAsset("Просто колодец?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "<#FF0000>[death]  dAnjur. doo nawt Opehn.  [death]<#FFFFFF>", new LocalizedAsset("<color=#FF0000>[death] ОПАСНО! НЕ ОТКРЫВАТЬ! [death]</color>", new(FontStyle.Normal, Color.white, 40, 800f, 200f, TextAnchor.UpperCenter, HorizontalWrapMode.Wrap)) },
        { "`kwehstuhgawn <#3333FF>[hexagram]<#FFFFFF> gOz hEr'", new LocalizedAsset("Место для <color=#3333FF>[hexagram]</color> квестагона", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "`kwehstuhgawn <#33FF33>[hexagram]<#FFFFFF> gOz hEr'", new LocalizedAsset("Место для <color=#33FF33>[hexagram]</color> квестагона", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "`kwehstuhgawn <#FF3333>[hexagram]<#FFFFFF> gOz hEr'", new LocalizedAsset("Место для <color=#FF3333>[hexagram]</color> квестагона", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "<ff6666>! ! [death] dAnjur [death] ! !", new LocalizedAsset("<color=#FF6666>! ! [death] ОПАСНО [death] ! !</color>", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },

        // Areas
        { "#uh fR $or", new LocalizedAsset("Дальний Берег", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaTitle)) },
        { "#uh spAs #aht iz nawt hEr nor #Ar", new LocalizedAsset("Пространство, которого нет ни здесь, ни там", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "wehst furnis", new LocalizedAsset("Западная плавильня", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaTitle)) },
        { "drawi^ lIt fruhm dEp bElO", new LocalizedAsset("Черпая свет из глубоких недр", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "rooinz uhv fortrehs", new LocalizedAsset("Руины крепости", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "bE kArfoul", new LocalizedAsset("Будь осторожен", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "uh grAt hOl in #E ur%", new LocalizedAsset("Огромная яма в земле", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "wuhn uhv mehnE wAz too #uh hErOz grAv", new LocalizedAsset("Один из многих путей к Могиле Героя", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "uh sEkrit kAv #A hahv forgawtin", new LocalizedAsset("Забытая ими тайная пещера", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "fluhdid lAr bEnE% #uh surfis", new LocalizedAsset("Затопленное под землёй логово", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "hoo iz ehn$rInd hEr, if #uh hErO lIz in #uh $or?", new LocalizedAsset("Кто покоится здесь, если Герой - на Дальнем берегу?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "#uh wehst ehj uhv uh grAt pahlis", new LocalizedAsset("Западный край великого дворца", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "#uh furst behl #uh hErO struhk", new LocalizedAsset("Первый колокол, в который ударил Герой", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "#uh sehkuhnd behl #uh hErO struhk", new LocalizedAsset("Второй колокол, в который ударил Герой", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "gAt too #uh fR $or", new LocalizedAsset("Врата на Дальний Берег", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "#A vehnurAt uh strAnj rehlik", new LocalizedAsset("Они почитают странную реликвию", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "gRdhows wuhn", new LocalizedAsset("Первый сторожевой пост", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "gRdhows too", new LocalizedAsset("Второй сторожевой пост", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "hOl in tIm", new LocalizedAsset("Дыра во времени", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "#uh hErOz grAv", new LocalizedAsset("Могила Героя", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },
        { "hEr it stRtid", new LocalizedAsset("Здесь всё началось", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.AreaDescription)) },

        // Bosses
        // -> BossAnnouncer
        { "#uh kwEn uhv #Oz hoo pik #uh bOnz uhv #is lahnd", new LocalizedAsset("Королева тех, кто гложет кости этой земли", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.BossDescription)) },
        { "#uh lahst fuh^k$uhni^ wor muh$En", new LocalizedAsset("Последняя действующая машина войны", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.BossDescription)) },
        { "#uh %Evi^ skawlur hoo sEks #uh kraws buht duhz nawt uhndurstahnd", new LocalizedAsset("Учёный-вор, ищущий Крест, но не понимающий его сути", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.BossDescription)) },
        { "kahptin uhv #uh gRd", new LocalizedAsset("Капитан стражи", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.BossDescription)) },
        { "uh slEpi^ gRdEin, wuhn uhv mehnE", new LocalizedAsset("Спящий страж, один из многих", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.BossDescription)) },

        // Not required \ Optional
        //{ "ehmptE...", new LocalizedAsset("Пусто...", TextLayoutStyle.GetTemplate(StyleTemplate.SignText)) },

        // Not Used ?
        { "hows uhv #E ehvur sEl", new LocalizedAsset("Дом Вечной Печати", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "3 vAnz wEv uh jAl in #uh fR $or, 3 kEz sEl #E Ar", new LocalizedAsset("3 вены ткут тюрьму на Далёком Берегу, 3 ключа запечатывают Наследника", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "tAk kwehstuhgawn <#3333FF>[hexagram]<#FFFFFF>?", new LocalizedAsset("Взять квестагон <color=#3333FF>[hexagram]</color>?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "$rIn [life]. giv 4 \"offering\"", new LocalizedAsset("Алтарь [life]. Принести 4 \"подношения\".", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "fownd \"offering\". yoos 4 for [life], [stamina], or [magic].", new LocalizedAsset("Найдено \"подношение\".\nИспользуй 4 шт. для [life], [stamina] или [magic].", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "\"combined \" [money] \" into 1\" [bigmoney]", new LocalizedAsset("Объединено [money] в [bigmoney].", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "tAk \"Big Door\" sEl [seal]<ffffff>?", new LocalizedAsset("Взять печать от Большой Двери?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "<ffff00>\"Big Door\" sEl [seal]<ffffff>, hOl", new LocalizedAsset("Печать от <color=#FFFF00>Большой Двери</color>, полная", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },
        { "<ffff00>\"Big Door\" sEl [seal]<ffffff>... hahf", new LocalizedAsset("Печать от <color=#FFFF00>Большой Двери</color>... половина", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },
        { "yoo fownd [cog] for \"gate\"!", new LocalizedAsset("Ты нашёл [cog] от ворот!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UINotificationText)) },
        { "dah$: \"use button (x)\"", new LocalizedAsset("Перекат: используй кнопку (x)", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "\"Life Pts. went up!\"", new LocalizedAsset("ХП повышено!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "\"Evade/Block Pts. went up!\"", new LocalizedAsset("ОВ повышены!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "\"Def. Power went up!\"", new LocalizedAsset("ЗАЩ повышена!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "\"Att. Power went up!\"", new LocalizedAsset("АТК повышена!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "\"Potion Eff. went up!\"", new LocalizedAsset("Зелье эффективнее!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
    };

    private static readonly Dictionary<string, LocalizedAsset> PartialElements = new(StringComparer.OrdinalIgnoreCase)
    {
        // Signs
        { "This way to town__0", new LocalizedAsset("[arrow_left] Дорога в \"Город\"\n<color=#66FF44>(Руины Старой деревни)</color>", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "this way to West Garden__0", new LocalizedAsset("Путь к Западному саду", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "too |ringbell_2|  uh behl,", new LocalizedAsset("Бей по колоколу,\nзвони в колокол.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "#E awltur hahz nO sOl.", new LocalizedAsset("Померло.\nАлтарь лишён души.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "prA too vizit #Ar grAv", new LocalizedAsset("Здесь покоится Герой.\nПомолись, чтобы узреть его гробницу.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "#Ez gifts R fawls. sEk", new LocalizedAsset("Призрак, эти дары - мнимые. Ищи Могилу Героя.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
        { "wi% 3 kEz wE sEld #E Ar.", new LocalizedAsset("[hexagram]\n[hexagram]  [hexagram]\n\nТремя ключами мы запечатали Наследника.\nКлючи - не игрушки.\nИскатели Руин, убирайтесь прочь.", new(FontStyle.Normal, Color.white, 40, 800f, 600f, TextAnchor.UpperCenter, HorizontalWrapMode.Wrap)) },
        { "[death] |Darkwoodsentrance sign__0| [death]", new LocalizedAsset("[death] ОПАСНО [death]\nПРОХОД ЗАКРЫТ", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },

        // NPC
        // см. NpcDialogue
        { "wehl wehl wehl", new LocalizedAsset("Колодец как колодец...\n---\n. . .\n---\n...ой, извини.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "npc_gen_somethingbad", new LocalizedAsset("В храме витает напряжение... Похоже, случилось что-то ужасное.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "doo yoo uhgrE?", new LocalizedAsset("Всё становится прекраснее, когда превращается в руины.\n---\nСогласен?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "sO big!", new LocalizedAsset("Такие огромные!\nНеужели они и вправду такие?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "yor brAv...", new LocalizedAsset("О, привет! Я тут просто отдыхаю.\n---\nТы идёшь на болото?\nНу ты и храбрец...", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "Im sO tIurd...", new LocalizedAsset("Я так устал...\n---\nХр-р-р-р...", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "trIi^ owt uh noo louk?", new LocalizedAsset("Примеряешь новый облик?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "wAr iz yor hOm?", new LocalizedAsset("Привет, ты новенький?\n---\nГде твой дом?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "I rahn uh stor, wuhns", new LocalizedAsset("Когда-то у меня был свой магазин. Но люди обычно просто воровали вещи.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "wuht hahpind...", new LocalizedAsset("Что тут произошло?.. Мне грустно, когда я смотрю на это...", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "npc_gen_incredibleTreasure", new LocalizedAsset("Собор пугает меня, но я слышал, там лежит невероятное сокровище.\n---\nЕго называют Лаврами Героя.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "hahv yoo hurd #E Old him?", new LocalizedAsset("Слышал ли ты Старый Гимн?\n---\nИщи Золотую тропу.\n---\n...\n---\nЗвучит немного глупо.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "uh~lahs, uh~lahs, uh~lahs!", new LocalizedAsset("Увы, увы, увы!\nНеужели нужно было сделать 4-й ключ?\n---\nНет... Они бы и его нашли...", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "fi$ fi$ fi$!", new LocalizedAsset("Рыбка, рыбка, рыбка!\n---\nЯ тут рыбку ловлю!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "wow wow wow", new LocalizedAsset("Ого...\n---\nОсадной машины было недостаточно.\n---\nНу и ну....", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "hI. #is wA gOz too", new LocalizedAsset("Привет. Этот путь ведет к Могиле Героя...\n---\n...но там водятся какие-то странные твари.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "hEr too glOt?", new LocalizedAsset("Пришёл позлорадствовать?\n... идиот.\n---\nТы всё-таки сделал это. Освободил Наследника, и вот к чему это привело.\n---\nТеперь ты должен либо победить его и занять его место,\n---\nлибо найти Святой Крест и поделиться своей мудростью.\n---\n...Удачи с этим.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "hoo woud doo suhJ uh %i^?", new LocalizedAsset("Кто бы мог сделать такое?\nЛибо Герой, либо Глупец...", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "#Arz uh mOs in mI hOs...", new LocalizedAsset("В моём доме завелись мыши...\n---\nЧто мне с этим делать?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "doo #A sownd fuhnE too yoo?", new LocalizedAsset("Они издают странные звуки, да?\n---\nХотя, по-моему, ничего особенного.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "Im dahnsi^ #uh dahns uhv", new LocalizedAsset("Я исполняю танец Святого Креста.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "I dOnt %i^k yoo kahn geht intoo", new LocalizedAsset("Вряд ли тебе удастся войти в Собор без лунного света.\n---\nНо с другой стороны, Герои умеют удивлять.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "suhmwuhn touk owt #uh \"npc_gen_siegeEngine\"?", new LocalizedAsset("Кто-то уничтожил Осадную машину?\nНевероятно!", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "hahv yoo fownd #uh \"npc_gen_holycross\"?", new LocalizedAsset("Ты уже нашёл Святой крест?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "buht its skArE now...", new LocalizedAsset("Раньше я ходил в Сады, но теперь там просто жуть...", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "doo yoo sEk #uh \"npc_gen_cathedral\"?", new LocalizedAsset("Ищешь Собор? Помни, что ты всего лишь призрак.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "#is wuhn iz \"npc_gen_dead\".", new LocalizedAsset("Ещё один мёртв. Раньше они были дворцовой стражей, а теперь лишь удобрение для цветов.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "uh \"npc_gen_bigfight\" wuhz hEr", new LocalizedAsset("Давным-давно здесь была Великая Битва.\n---\n...или на прошлой неделе?\n---\nВсё так... туманно.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },

        //Not required \ Optional
        //{ "weh Es sow nor", new LocalizedAsset("З В Ю С\nС Ю В З\nС В Ю З\nС Ю В З", TextLayoutStyle.GetTemplate(StyleTemplate.SignText)) },

        // Not Used ?
        { "|quarry down danger__0|", new LocalizedAsset("ОПАСНО\n[death][death][death]", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) }, // |quarry down danger__0|\nwAr mahsk!\n[death][death][death]
        { "owt uhv #uh maw...", new LocalizedAsset("Покинув этот зев...", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "I ahm frE.", new LocalizedAsset("Я на свободе.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "tInE wuhn... rooin sEkur.", new LocalizedAsset("Кроха... Искатель Руин.\nТы зашел так далеко.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "Ad mE, rooin sEkur! #uh vois uhv #E Ar droo yoo hEr", new LocalizedAsset("На помощь, Искатель Руин!\n---\nЭто голос ветра\nпривёл тебя сюда.", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.NPCDialogue)) },
        { "Jooz yor fAt, rooin sEkur.", new LocalizedAsset("Выбери свою судьбу, Искатель Руин. Поделись своей мудростью и обретёшь свободу?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.SignText)) },
    };

    private static readonly Dictionary<string, LocalizedAsset> ParameterizedElements = new(StringComparer.OrdinalIgnoreCase)
    {
        { "bI for?", new LocalizedAsset("Купить за {0} [money]?", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
        { "wi$iz mAd |Well Message for coin count__0|", new LocalizedAsset("Желаний загадано: {0}", TextLayoutStyle.GetTemplate(TextLayoutStyle.StyleTemplate.UIMessageText)) },
    };

    public static LocalizedAsset GetAsset(string englishKey)
    {
        if (string.IsNullOrEmpty(englishKey)) return null;

        LocalizedAsset asset = FindExact(KeyedElements, englishKey);
        if (asset != null) return asset;

        asset = FindParameterized(ParameterizedElements, englishKey);
        if (asset != null) return asset;

        return FindPartial(PartialElements, englishKey);
    }

    private static LocalizedAsset FindExact(Dictionary<string, LocalizedAsset> dict, string key)
    {
        return dict.TryGetValue(key, out LocalizedAsset exactMatch) ? exactMatch : null;
    }

    private static LocalizedAsset FindPartial(Dictionary<string, LocalizedAsset> dict, string gameRawText)
    {
        foreach (KeyValuePair<string, LocalizedAsset> pair in dict)
        {
            if (gameRawText.Contains(pair.Key))
            {
                return pair.Value;
            }
        }

        return null;
    }

    private static LocalizedAsset FindParameterized(Dictionary<string, LocalizedAsset> dict, string gameRawText)
    {
        const string buyKey = "bI for?";
        if (dict.TryGetValue(buyKey, out LocalizedAsset buyAsset) && buyAsset.Pages.Length > 0)
        {
            Match match = Regex.Match(gameRawText, @"bI for (\d+) \[money\]\?");
            if (match.Success)
            {
                string number = match.Groups[1].Value;
                string processedText = buyAsset.Pages[0].Replace("{0}", number);

                return new LocalizedAsset(processedText, buyAsset.Style, buyAsset.UseTypewriter);
            }
        }

        const string wellKey = "wi$iz mAd |Well Message for coin count__0|";
        if (dict.TryGetValue(wellKey, out LocalizedAsset wellAsset) && wellAsset.Pages.Length > 0)
        {
            if (gameRawText.StartsWith(wellKey, StringComparison.OrdinalIgnoreCase))
            {
                string tail = gameRawText.Substring(wellKey.Length).Trim();

                if (Regex.IsMatch(tail, @"^\d+$"))
                {
                    string processedText = wellAsset.Pages[0].Replace("{0}", tail);

                    return new LocalizedAsset(processedText, wellAsset.Style, wellAsset.UseTypewriter);
                }
            }
        }

        return null;
    }
}

// ============================================================================
// Sprite Map
// ============================================================================

public static class TagToSpriteMapping
{
    private static readonly Dictionary<string, string> Map = new(StringComparer.OrdinalIgnoreCase)
    {
        { "death", "Alphabet New_91" },
        { "hexagram", "Alphabet New_98" },
        { "sword", "Alphabet New_93" },
        { "money", "Alphabet New_92" },
        { "key", "Alphabet New_97" },
        { "life", "Alphabet New_95" },
        { "seal", "Alphabet New_99" },
        { "arrow_right", "Alphabet New_106" },
        { "arrow_left", "Alphabet New_108" },
    };

    public static string GetSpriteName(string tagName)
    {
        return Map.TryGetValue(tagName, out string spriteName) ? spriteName : tagName;
    }
}

// ============================================================================
// Text Style
// ============================================================================

public class TextLayoutStyle(FontStyle style,
                                Color color,
                                int size,
                                float w,
                                float h,
                                TextAnchor align,
                                HorizontalWrapMode wrap
                            )
{
    public enum StyleTemplate
    {
        UIMessageText,
        UINotificationText,
        AreaTitle,
        AreaDescription,
        BossTitle,
        BossDescription,
        SignText,
        NPCDialogue
    }

    public FontStyle FontStyle { get; set; } = style;
    public Color FontColor { get; set; } = color;
    public int FontSize { get; set; } = size;
    public float Width { get; set; } = w;
    public float Height { get; set; } = h;
    public TextAnchor Alignment { get; set; } = align;
    public HorizontalWrapMode WrapMode { get; set; } = wrap;

    public static TextLayoutStyle GetTemplate(StyleTemplate template)
    {
        return template switch
        {

            StyleTemplate.UIMessageText =>
                new(FontStyle.Normal, Color.white, 50, 500f, 200f, TextAnchor.UpperCenter, HorizontalWrapMode.Wrap),

            StyleTemplate.UINotificationText =>
                new(FontStyle.Normal, Color.white, 40, 500f, 200f, TextAnchor.UpperCenter, HorizontalWrapMode.Wrap),

            StyleTemplate.AreaTitle =>
                new(FontStyle.Bold, Color.white, 40, 800f, 80f, TextAnchor.UpperLeft, HorizontalWrapMode.Wrap),

            StyleTemplate.AreaDescription =>
                new(FontStyle.Bold, Color.white, 28, 800f, 60f, TextAnchor.MiddleLeft, HorizontalWrapMode.Wrap),

            StyleTemplate.BossTitle =>
                new(FontStyle.Normal, Color.white, 18, 800f, 100f, TextAnchor.MiddleCenter, HorizontalWrapMode.Wrap),

            StyleTemplate.BossDescription =>
                new(FontStyle.Normal, Color.white, 24, 800f, 100f, TextAnchor.UpperCenter, HorizontalWrapMode.Wrap),

            StyleTemplate.SignText =>
                new(FontStyle.Normal, Color.white, 40, 500f, 200f, TextAnchor.UpperCenter, HorizontalWrapMode.Wrap),

            StyleTemplate.NPCDialogue =>
                new(FontStyle.Normal, Color.white, 60, 550f, 160f, TextAnchor.UpperLeft, HorizontalWrapMode.Wrap),

            _ =>
                new(FontStyle.Normal, Color.white, 16, 400f, 60f, TextAnchor.MiddleCenter, HorizontalWrapMode.Wrap)
        };
    }
}