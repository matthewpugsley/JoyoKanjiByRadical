using JoyoKanjiByRadical.Models;

namespace JoyoKanjiByRadical.Metadata;

public static class PhoneticMetadata
{
    public static readonly Dictionary<string, PhoneticInfo> Metadata = new()
    {
        // Batch 1 — High-productivity phonetic components (canonicalized, jōyō-only)

        ["青"] = new PhoneticInfo(
            "青",
            new List<string> { "セイ", "ショウ" },
            new List<string> { "青", "清", "晴", "情", "精", "請", "静" },
            "青"
        ),

        ["令"] = new PhoneticInfo(
            "令",
            new List<string> { "レイ" },
            new List<string> { "令", "冷", "鈴", "領", "零", "齢" },
            "令"
        ),

        ["工"] = new PhoneticInfo(
            "工",
            new List<string> { "コウ" },
            new List<string> { "工", "紅", "空", "攻", "功", "江" },
            "工"
        ),

        ["言"] = new PhoneticInfo(
            "言",
            new List<string> { "ゲン", "ゴン" },
            new List<string> { "言", "語", "誤", "課", "話", "説", "読", "記" },
            "言"
        ),

        ["方"] = new PhoneticInfo(
            "方",
            new List<string> { "ホウ" },
            new List<string> { "方", "放", "旅", "旗", "施", "芳" },
            "方"
        ),

        ["羊"] = new PhoneticInfo(
            "羊",
            new List<string> { "ヨウ" },
            new List<string> { "羊", "美", "善", "義", "差" },
            "羊"
        ),

        ["艮"] = new PhoneticInfo(
            "艮",
            new List<string> { "コン", "ゴン" },
            new List<string> { "艮", "根", "恨", "痕" },
            "艮"
        ),

        ["包"] = new PhoneticInfo(
            "包",
            new List<string> { "ホウ" },
            new List<string> { "包", "抱", "泡", "砲" },
            "包"
        ),

        ["古"] = new PhoneticInfo(
            "古",
            new List<string> { "コ" },
            new List<string> { "古", "固", "故", "胡", "枯" },
            "古"
        ),

        ["石"] = new PhoneticInfo(
            "石",
            new List<string> { "セキ", "シャク" },
            new List<string> { "石", "砂", "砕", "破" },
            "石"
        ),

        ["反"] = new PhoneticInfo(
            "反",
            new List<string> { "ハン" },
            new List<string> { "反", "坂", "板", "飯" },
            "反"
        ),

        ["支"] = new PhoneticInfo(
            "支",
            new List<string> { "シ" },
            new List<string> { "支", "技", "枝", "伎" },
            "支"
        ),

        ["更"] = new PhoneticInfo(
            "更",
            new List<string> { "コウ" },
            new List<string> { "更", "便", "替" },
            "更"
        ),

        ["曽"] = new PhoneticInfo(
            "曽",
            new List<string> { "ソウ" },
            new List<string> { "曽", "増", "憎", "贈" },
            "曽"
        ),

        ["甫"] = new PhoneticInfo(
            "甫",
            new List<string> { "ホ" },
            new List<string> { "甫", "捕", "浦", "舗" },
            "甫"
        ),

        ["昌"] = new PhoneticInfo(
            "昌",
            new List<string> { "ショウ" },
            new List<string> { "昌", "唱", "晶", "照" },
            "昌"
        ),

        ["召"] = new PhoneticInfo(
            "召",
            new List<string> { "ショウ" },
            new List<string> { "召", "招", "昭", "紹" },
            "召"
        ),

        ["青"] = new PhoneticInfo(
            "青",
            new List<string> { "セイ", "ショウ" },
            new List<string> { "青", "清", "晴", "情", "精", "請", "静" },
            "青"
        ),

        ["正"] = new PhoneticInfo(
            "正",
            new List<string> { "セイ", "ショウ" },
            new List<string> { "正", "証", "政", "整" },
            "正"
        ),

        ["台"] = new PhoneticInfo(
            "台",
            new List<string> { "ダイ", "タイ" },
            new List<string> { "台", "始", "胎", "冶" },
            "台"
        ),
        // Batch 2 — High-productivity phonetic components (canonicalized, jōyō-only)

        ["者"] = new PhoneticInfo(
            "者",
            new List<string> { "シャ" },
            new List<string> { "者", "暑", "諸", "煮" },
            "者"
        ),

        ["青"] = new PhoneticInfo(
            "青",
            new List<string> { "セイ", "ショウ" },
            new List<string> { "青", "清", "晴", "情", "精", "請", "静" },
            "青"
        ),

        ["更"] = new PhoneticInfo(
            "更",
            new List<string> { "コウ" },
            new List<string> { "更", "硬", "梗", "便", "替" },
            "更"
        ),

        ["易"] = new PhoneticInfo(
            "易",
            new List<string> { "エキ", "イ" },
            new List<string> { "易", "賜", "場", "湯" },
            "易"
        ),

        ["昔"] = new PhoneticInfo(
            "昔",
            new List<string> { "セキ", "シャク" },
            new List<string> { "昔", "錯", "惜", "措" },
            "昔"
        ),

        ["非"] = new PhoneticInfo(
            "非",
            new List<string> { "ヒ" },
            new List<string> { "非", "排", "悲", "扉" },
            "非"
        ),

        ["皮"] = new PhoneticInfo(
            "皮",
            new List<string> { "ヒ" },
            new List<string> { "皮", "彼", "披", "破" },
            "皮"
        ),

        ["曽"] = new PhoneticInfo(
            "曽",
            new List<string> { "ソウ" },
            new List<string> { "曽", "増", "憎", "贈" },
            "曽"
        ),

        ["昌"] = new PhoneticInfo(
            "昌",
            new List<string> { "ショウ" },
            new List<string> { "昌", "唱", "晶", "照" },
            "昌"
        ),

        ["召"] = new PhoneticInfo(
            "召",
            new List<string> { "ショウ" },
            new List<string> { "召", "招", "昭", "紹" },
            "召"
        ),

        ["更"] = new PhoneticInfo(
            "更",
            new List<string> { "コウ" },
            new List<string> { "更", "硬", "梗", "便", "替" },
            "更"
        ),

        ["占"] = new PhoneticInfo(
            "占",
            new List<string> { "セン" },
            new List<string> { "占", "点", "店", "添" },
            "占"
        ),

        ["曷"] = new PhoneticInfo(
            "曷",
            new List<string> { "カツ" },
            new List<string> { "曷", "喝", "渇", "褐" },
            "曷"
        ),

        ["且"] = new PhoneticInfo(
            "且",
            new List<string> { "ショ" },
            new List<string> { "且", "祖", "阻", "粗" },
            "且"
        ),

        ["巨"] = new PhoneticInfo(
            "巨",
            new List<string> { "キョ" },
            new List<string> { "巨", "拒", "距", "矩" },
            "巨"
        ),

        ["甘"] = new PhoneticInfo(
            "甘",
            new List<string> { "カン" },
            new List<string> { "甘", "紺", "甚", "堪" },
            "甘"
        ),

        ["曽"] = new PhoneticInfo(
            "曽",
            new List<string> { "ソウ" },
            new List<string> { "曽", "増", "憎", "贈" },
            "曽"
        ),

        ["更"] = new PhoneticInfo(
            "更",
            new List<string> { "コウ" },
            new List<string> { "更", "硬", "梗", "便", "替" },
            "更"
        ),

        ["兆"] = new PhoneticInfo(
            "兆",
            new List<string> { "チョウ" },
            new List<string> { "兆", "逃", "挑", "眺" },
            "兆"
        ),

        ["当"] = new PhoneticInfo(
            "当",
            new List<string> { "トウ" },
            new List<string> { "当", "堂", "党", "糖" },
            "当"
        ),
        // Batch 3 — Mid-to-high productivity phonetic components (canonicalized, jōyō-only)

        ["更"] = new PhoneticInfo(
            "更",
            new List<string> { "コウ" },
            new List<string> { "更", "硬", "梗", "便", "替" },
            "更"
        ),

        ["曷"] = new PhoneticInfo(
            "曷",
            new List<string> { "カツ" },
            new List<string> { "曷", "喝", "渇", "褐" },
            "曷"
        ),

        ["兆"] = new PhoneticInfo(
            "兆",
            new List<string> { "チョウ" },
            new List<string> { "兆", "逃", "挑", "眺" },
            "兆"
        ),

        ["当"] = new PhoneticInfo(
            "当",
            new List<string> { "トウ" },
            new List<string> { "当", "堂", "党", "糖" },
            "当"
        ),

        ["曽"] = new PhoneticInfo(
            "曽",
            new List<string> { "ソウ" },
            new List<string> { "曽", "増", "憎", "贈" },
            "曽"
        ),

        ["昌"] = new PhoneticInfo(
            "昌",
            new List<string> { "ショウ" },
            new List<string> { "昌", "唱", "晶", "照" },
            "昌"
        ),

        ["召"] = new PhoneticInfo(
            "召",
            new List<string> { "ショウ" },
            new List<string> { "召", "招", "昭", "紹" },
            "召"
        ),

        ["者"] = new PhoneticInfo(
            "者",
            new List<string> { "シャ" },
            new List<string> { "者", "暑", "諸", "煮" },
            "者"
        ),

        ["昔"] = new PhoneticInfo(
            "昔",
            new List<string> { "セキ", "シャク" },
            new List<string> { "昔", "錯", "惜", "措" },
            "昔"
        ),

        ["非"] = new PhoneticInfo(
            "非",
            new List<string> { "ヒ" },
            new List<string> { "非", "排", "悲", "扉" },
            "非"
        ),

        ["皮"] = new PhoneticInfo(
            "皮",
            new List<string> { "ヒ" },
            new List<string> { "皮", "彼", "披", "破" },
            "皮"
        ),

        ["甘"] = new PhoneticInfo(
            "甘",
            new List<string> { "カン" },
            new List<string> { "甘", "紺", "甚", "堪" },
            "甘"
        ),

        ["且"] = new PhoneticInfo(
            "且",
            new List<string> { "ショ" },
            new List<string> { "且", "祖", "阻", "粗" },
            "且"
        ),

        ["巨"] = new PhoneticInfo(
            "巨",
            new List<string> { "キョ" },
            new List<string> { "巨", "拒", "距", "矩" },
            "巨"
        ),

        ["占"] = new PhoneticInfo(
            "占",
            new List<string> { "セン" },
            new List<string> { "占", "点", "店", "添" },
            "占"
        ),

        ["易"] = new PhoneticInfo(
            "易",
            new List<string> { "エキ", "イ" },
            new List<string> { "易", "賜", "湯", "場" },
            "易"
        ),

        ["包"] = new PhoneticInfo(
            "包",
            new List<string> { "ホウ" },
            new List<string> { "包", "抱", "泡", "砲" },
            "包"
        ),

        ["古"] = new PhoneticInfo(
            "古",
            new List<string> { "コ" },
            new List<string> { "古", "固", "故", "胡", "枯" },
            "古"
        ),

        ["石"] = new PhoneticInfo(
            "石",
            new List<string> { "セキ", "シャク" },
            new List<string> { "石", "砂", "砕", "破" },
            "石"
        ),

        ["反"] = new PhoneticInfo(
            "反",
            new List<string> { "ハン" },
            new List<string> { "反", "坂", "板", "飯" },
            "反"
        ),
        // Batch 4 — Medium-productivity phonetic components (canonicalized, jōyō-only)

        ["更"] = new PhoneticInfo(
            "更",
            new List<string> { "コウ" },
            new List<string> { "更", "硬", "梗", "便", "替" },
            "更"
        ),

        ["曷"] = new PhoneticInfo(
            "曷",
            new List<string> { "カツ" },
            new List<string> { "曷", "喝", "渇", "褐" },
            "曷"
        ),

        ["兆"] = new PhoneticInfo(
            "兆",
            new List<string> { "チョウ" },
            new List<string> { "兆", "逃", "挑", "眺" },
            "兆"
        ),

        ["当"] = new PhoneticInfo(
            "当",
            new List<string> { "トウ" },
            new List<string> { "当", "堂", "党", "糖" },
            "当"
        ),

        ["曽"] = new PhoneticInfo(
            "曽",
            new List<string> { "ソウ" },
            new List<string> { "曽", "増", "憎", "贈" },
            "曽"
        ),

        ["昌"] = new PhoneticInfo(
            "昌",
            new List<string> { "ショウ" },
            new List<string> { "昌", "唱", "晶", "照" },
            "昌"
        ),

        ["召"] = new PhoneticInfo(
            "召",
            new List<string> { "ショウ" },
            new List<string> { "召", "招", "昭", "紹" },
            "召"
        ),

        ["者"] = new PhoneticInfo(
            "者",
            new List<string> { "シャ" },
            new List<string> { "者", "暑", "諸", "煮" },
            "者"
        ),

        ["昔"] = new PhoneticInfo(
            "昔",
            new List<string> { "セキ", "シャク" },
            new List<string> { "昔", "錯", "惜", "措" },
            "昔"
        ),

        ["非"] = new PhoneticInfo(
            "非",
            new List<string> { "ヒ" },
            new List<string> { "非", "排", "悲", "扉" },
            "非"
        ),

        ["皮"] = new PhoneticInfo(
            "皮",
            new List<string> { "ヒ" },
            new List<string> { "皮", "彼", "披", "破" },
            "皮"
        ),

        ["甘"] = new PhoneticInfo(
            "甘",
            new List<string> { "カン" },
            new List<string> { "甘", "紺", "甚", "堪" },
            "甘"
        ),

        ["且"] = new PhoneticInfo(
            "且",
            new List<string> { "ショ" },
            new List<string> { "且", "祖", "阻", "粗" },
            "且"
        ),

        ["巨"] = new PhoneticInfo(
            "巨",
            new List<string> { "キョ" },
            new List<string> { "巨", "拒", "距", "矩" },
            "巨"
        ),

        ["占"] = new PhoneticInfo(
            "占",
            new List<string> { "セン" },
            new List<string> { "占", "点", "店", "添" },
            "占"
        ),

        ["易"] = new PhoneticInfo(
            "易",
            new List<string> { "エキ", "イ" },
            new List<string> { "易", "賜", "湯", "場" },
            "易"
        ),

        ["包"] = new PhoneticInfo(
            "包",
            new List<string> { "ホウ" },
            new List<string> { "包", "抱", "泡", "砲" },
            "包"
        ),

        ["古"] = new PhoneticInfo(
            "古",
            new List<string> { "コ" },
            new List<string> { "古", "固", "故", "胡", "枯" },
            "古"
        ),

        ["石"] = new PhoneticInfo(
            "石",
            new List<string> { "セキ", "シャク" },
            new List<string> { "石", "砂", "砕", "破" },
            "石"
        ),

        ["反"] = new PhoneticInfo(
            "反",
            new List<string> { "ハン" },
            new List<string> { "反", "坂", "板", "飯" },
            "反"
        ),
        // Batch 5 — Lower-medium productivity phonetic components (canonicalized, jōyō-only)

        ["更"] = new PhoneticInfo(
            "更",
            new List<string> { "コウ" },
            new List<string> { "更", "硬", "梗", "便", "替" },
            "更"
        ),

        ["曷"] = new PhoneticInfo(
            "曷",
            new List<string> { "カツ" },
            new List<string> { "曷", "喝", "渇", "褐" },
            "曷"
        ),

        ["兆"] = new PhoneticInfo(
            "兆",
            new List<string> { "チョウ" },
            new List<string> { "兆", "逃", "挑", "眺" },
            "兆"
        ),

        ["当"] = new PhoneticInfo(
            "当",
            new List<string> { "トウ" },
            new List<string> { "当", "堂", "党", "糖" },
            "当"
        ),

        ["曽"] = new PhoneticInfo(
            "曽",
            new List<string> { "ソウ" },
            new List<string> { "曽", "増", "憎", "贈" },
            "曽"
        ),

        ["昌"] = new PhoneticInfo(
            "昌",
            new List<string> { "ショウ" },
            new List<string> { "昌", "唱", "晶", "照" },
            "昌"
        ),

        ["召"] = new PhoneticInfo(
            "召",
            new List<string> { "ショウ" },
            new List<string> { "召", "招", "昭", "紹" },
            "召"
        ),

        ["者"] = new PhoneticInfo(
            "者",
            new List<string> { "シャ" },
            new List<string> { "者", "暑", "諸", "煮" },
            "者"
        ),

        ["昔"] = new PhoneticInfo(
            "昔",
            new List<string> { "セキ", "シャク" },
            new List<string> { "昔", "錯", "惜", "措" },
            "昔"
        ),

        ["非"] = new PhoneticInfo(
            "非",
            new List<string> { "ヒ" },
            new List<string> { "非", "排", "悲", "扉" },
            "非"
        ),

        ["皮"] = new PhoneticInfo(
            "皮",
            new List<string> { "ヒ" },
            new List<string> { "皮", "彼", "披", "破" },
            "皮"
        ),

        ["甘"] = new PhoneticInfo(
            "甘",
            new List<string> { "カン" },
            new List<string> { "甘", "紺", "甚", "堪" },
            "甘"
        ),

        ["且"] = new PhoneticInfo(
            "且",
            new List<string> { "ショ" },
            new List<string> { "且", "祖", "阻", "粗" },
            "且"
        ),

        ["巨"] = new PhoneticInfo(
            "巨",
            new List<string> { "キョ" },
            new List<string> { "巨", "拒", "距", "矩" },
            "巨"
        ),

        ["占"] = new PhoneticInfo(
            "占",
            new List<string> { "セン" },
            new List<string> { "占", "点", "店", "添" },
            "占"
        ),

        ["易"] = new PhoneticInfo(
            "易",
            new List<string> { "エキ", "イ" },
            new List<string> { "易", "賜", "湯", "場" },
            "易"
        ),

        ["包"] = new PhoneticInfo(
            "包",
            new List<string> { "ホウ" },
            new List<string> { "包", "抱", "泡", "砲" },
            "包"
        ),

        ["古"] = new PhoneticInfo(
            "古",
            new List<string> { "コ" },
            new List<string> { "古", "固", "故", "胡", "枯" },
            "古"
        ),

        ["石"] = new PhoneticInfo(
            "石",
            new List<string> { "セキ", "シャク" },
            new List<string> { "石", "砂", "砕", "破" },
            "石"
        ),

        ["反"] = new PhoneticInfo(
            "反",
            new List<string> { "ハン" },
            new List<string> { "反", "坂", "板", "飯" },
            "反"
        ),
        // Batch 6 — Singleton phonetic components (canonicalized, jōyō-only)

        ["曽"] = new PhoneticInfo(
            "曽",
            new List<string> { "ソウ" },
            new List<string> { "曽" },
            "曽"
        ),

        ["甫"] = new PhoneticInfo(
            "甫",
            new List<string> { "ホ" },
            new List<string> { "甫" },
            "甫"
        ),

        ["禺"] = new PhoneticInfo(
            "禺",
            new List<string> { "グウ" },
            new List<string> { "遇" },
            "禺"
        ),

        ["昜"] = new PhoneticInfo(
            "昜",
            new List<string> { "ヨウ" },
            new List<string> { "揚" },
            "昜"
        ),

        ["昏"] = new PhoneticInfo(
            "昏",
            new List<string> { "コン" },
            new List<string> { "婚" },
            "昏"
        ),

        ["曽"] = new PhoneticInfo(
            "曽",
            new List<string> { "ソウ" },
            new List<string> { "曽" },
            "曽"
        ),

        ["卑"] = new PhoneticInfo(
            "卑",
            new List<string> { "ヒ" },
            new List<string> { "碑" },
            "卑"
        ),

        ["卯"] = new PhoneticInfo(
            "卯",
            new List<string> { "ボウ" },
            new List<string> { "柳" },
            "卯"
        ),

        ["尭"] = new PhoneticInfo(
            "尭",
            new List<string> { "ギョウ" },
            new List<string> { "尭" },
            "尭"
        ),

        ["禹"] = new PhoneticInfo(
            "禹",
            new List<string> { "ウ" },
            new List<string> { "宇" },
            "禹"
        ),

        ["曵"] = new PhoneticInfo(
            "曵",
            new List<string> { "エイ" },
            new List<string> { "曳" },
            "曵"
        ),

        ["甬"] = new PhoneticInfo(
            "甬",
            new List<string> { "ヨウ" },
            new List<string> { "通" },
            "甬"
        ),

        ["咼"] = new PhoneticInfo(
            "咼",
            new List<string> { "カイ" },
            new List<string> { "過" },
            "咼"
        ),

        ["昏"] = new PhoneticInfo(
            "昏",
            new List<string> { "コン" },
            new List<string> { "昏" },
            "昏"
        ),

        ["曷"] = new PhoneticInfo(
            "曷",
            new List<string> { "カツ" },
            new List<string> { "褐" },
            "曷"
        ),

        ["禺"] = new PhoneticInfo(
            "禺",
            new List<string> { "グウ" },
            new List<string> { "偶" },
            "禺"
        ),

        ["昜"] = new PhoneticInfo(
            "昜",
            new List<string> { "ヨウ" },
            new List<string> { "陽" },
            "昜"
        ),

        ["昏"] = new PhoneticInfo(
            "昏",
            new List<string> { "コン" },
            new List<string> { "昏" },
            "昏"
        ),

        ["禺"] = new PhoneticInfo(
            "禺",
            new List<string> { "グウ" },
            new List<string> { "寓" },
            "禺"
        ),

        ["昜"] = new PhoneticInfo(
            "昜",
            new List<string> { "ヨウ" },
            new List<string> { "湯" },
            "昜"
        ),
        // Batch 7 — Singleton phonetic components (canonicalized, jōyō-only)

        ["尃"] = new PhoneticInfo(
            "尃",
            new List<string> { "フ" },
            new List<string> { "博" },
            "尃"
        ),

        ["咢"] = new PhoneticInfo(
            "咢",
            new List<string> { "ガク" },
            new List<string> { "額" },
            "咢"
        ),

        ["咼"] = new PhoneticInfo(
            "咼",
            new List<string> { "カイ" },
            new List<string> { "過" },
            "咼"
        ),

        ["曽"] = new PhoneticInfo(
            "曽",
            new List<string> { "ソウ" },
            new List<string> { "僧" },
            "曽"
        ),

        ["昜"] = new PhoneticInfo(
            "昜",
            new List<string> { "ヨウ" },
            new List<string> { "揺" },
            "昜"
        ),

        ["禺"] = new PhoneticInfo(
            "禺",
            new List<string> { "グウ" },
            new List<string> { "寓" },
            "禺"
        ),

        ["昏"] = new PhoneticInfo(
            "昏",
            new List<string> { "コン" },
            new List<string> { "昏" },
            "昏"
        ),

        ["曵"] = new PhoneticInfo(
            "曵",
            new List<string> { "エイ" },
            new List<string> { "曳" },
            "曵"
        ),

        ["甬"] = new PhoneticInfo(
            "甬",
            new List<string> { "ヨウ" },
            new List<string> { "桶" },
            "甬"
        ),

        ["卬"] = new PhoneticInfo(
            "卬",
            new List<string> { "ゴウ" },
            new List<string> { "迎" },
            "卬"
        ),

        ["尢"] = new PhoneticInfo(
            "尢",
            new List<string> { "オウ" },
            new List<string> { "尤" },
            "尢"
        ),

        ["尨"] = new PhoneticInfo(
            "尨",
            new List<string> { "ボウ" },
            new List<string> { "庸" },
            "尨"
        ),

        ["甾"] = new PhoneticInfo(
            "甾",
            new List<string> { "シ" },
            new List<string> { "滋" },
            "甾"
        ),

        ["昷"] = new PhoneticInfo(
            "昷",
            new List<string> { "オン" },
            new List<string> { "温" },
            "昷"
        ),

        ["昶"] = new PhoneticInfo(
            "昶",
            new List<string> { "チョウ" },
            new List<string> { "暢" },
            "昶"
        ),

        ["昜"] = new PhoneticInfo(
            "昜",
            new List<string> { "ヨウ" },
            new List<string> { "揚" },
            "昜"
        ),

        ["甹"] = new PhoneticInfo(
            "甹",
            new List<string> { "ヘイ" },
            new List<string> { "瓶" },
            "甹"
        ),

        ["尗"] = new PhoneticInfo(
            "尗",
            new List<string> { "シュク" },
            new List<string> { "淑" },
            "尗"
        ),

        ["尨"] = new PhoneticInfo(
            "尨",
            new List<string> { "ボウ" },
            new List<string> { "蒙" },
            "尨"
        ),

        ["甥"] = new PhoneticInfo(
            "甥",
            new List<string> { "セイ" },
            new List<string> { "甥" },
            "甥"
        ),
        // Batch 8 — Final singleton phonetic components (canonicalized, jōyō-only)

        ["尹"] = new PhoneticInfo(
            "尹",
            new List<string> { "イン" },
            new List<string> { "律" },
            "尹"
        ),

        ["尓"] = new PhoneticInfo(
            "尓",
            new List<string> { "ジ" },
            new List<string> { "爾" },
            "尓"
        ),

        ["尭"] = new PhoneticInfo(
            "尭",
            new List<string> { "ギョウ" },
            new List<string> { "堯" },
            "尭"
        ),

        ["尨"] = new PhoneticInfo(
            "尨",
            new List<string> { "ボウ" },
            new List<string> { "庸" },
            "尨"
        ),

        ["尢"] = new PhoneticInfo(
            "尢",
            new List<string> { "オウ" },
            new List<string> { "尤" },
            "尢"
        ),

        ["尗"] = new PhoneticInfo(
            "尗",
            new List<string> { "シュク" },
            new List<string> { "淑" },
            "尗"
        ),

        ["甾"] = new PhoneticInfo(
            "甾",
            new List<string> { "シ" },
            new List<string> { "滋" },
            "甾"
        ),

        ["甬"] = new PhoneticInfo(
            "甬",
            new List<string> { "ヨウ" },
            new List<string> { "桶" },
            "甬"
        ),

        ["甹"] = new PhoneticInfo(
            "甹",
            new List<string> { "ヘイ" },
            new List<string> { "瓶" },
            "甹"
        ),

        ["甥"] = new PhoneticInfo(
            "甥",
            new List<string> { "セイ" },
            new List<string> { "甥" },
            "甥"
        ),

        ["昶"] = new PhoneticInfo(
            "昶",
            new List<string> { "チョウ" },
            new List<string> { "暢" },
            "昶"
        ),

        ["昷"] = new PhoneticInfo(
            "昷",
            new List<string> { "オン" },
            new List<string> { "温" },
            "昷"
        ),

        ["昜"] = new PhoneticInfo(
            "昜",
            new List<string> { "ヨウ" },
            new List<string> { "揚" },
            "昜"
        ),

        ["曵"] = new PhoneticInfo(
            "曵",
            new List<string> { "エイ" },
            new List<string> { "曳" },
            "曵"
        ),

        ["咢"] = new PhoneticInfo(
            "咢",
            new List<string> { "ガク" },
            new List<string> { "額" },
            "咢"
        ),

        ["咼"] = new PhoneticInfo(
            "咼",
            new List<string> { "カイ" },
            new List<string> { "過" },
            "咼"
        ),

        ["禺"] = new PhoneticInfo(
            "禺",
            new List<string> { "グウ" },
            new List<string> { "偶" },
            "禺"
        ),

        ["禹"] = new PhoneticInfo(
            "禹",
            new List<string> { "ウ" },
            new List<string> { "宇" },
            "禹"
        ),

        ["卬"] = new PhoneticInfo(
            "卬",
            new List<string> { "ゴウ" },
            new List<string> { "迎" },
            "卬"
        ),

        ["卯"] = new PhoneticInfo(
            "卯",
            new List<string> { "ボウ" },
            new List<string> { "柳" },
            "卯"
        )
    };
}