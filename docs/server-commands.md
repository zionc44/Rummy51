# פקודות שימושיות לשרת

כל הפקודות כאן רצות **על השרת**, אחרי התחברות ב-SSH, אלא אם כתוב אחרת.
רוב הפקודות של Docker צריכות לרוץ מתוך התיקייה `/opt/rummy51/deploy`,
ולכן הן מתחילות ב-`cd` אליה.

איך השרת בנוי ולמה - ב-[`hosting.md`](hosting.md).

## התחברות

מהמחשב הנייד:

```bash
ssh root@playrummy51.com
```

הדומיין מפנה לשרת, אז לא צריך לזכור את כתובת ה-IP. בפעם הראשונה עם השם
הזה SSH ישאל שוב על טביעת האצבע - עונים `yes`.

יציאה מהשרת:

```bash
exit
```

## עדכון האתר אחרי push

```bash
cd /opt/rummy51 && git pull && cd deploy && docker compose up -d --build
```

מוריד את הקוד מ-GitHub, בונה את האפליקציה מחדש ומחליף רק אותה. כל
השולחנות הפתוחים הולכים לאיבוד.

## מה רץ עכשיו

```bash
cd /opt/rummy51/deploy && docker compose ps
```

שלוש שורות - `caddy`, `app`, `db` - בכולן `Up`, וליד `db` גם `(healthy)`.

## לוגים

```bash
cd /opt/rummy51/deploy && docker compose logs --tail 100 app
```

100 השורות האחרונות של האפליקציה. במקום `app` אפשר `caddy` או `db`.

לעקוב אחרי הלוג בזמן אמת (יציאה ב-Ctrl+C):

```bash
cd /opt/rummy51/deploy && docker compose logs -f app
```

## אתחול

רק האפליקציה:

```bash
cd /opt/rummy51/deploy && docker compose restart app
```

שלוש הקופסאות:

```bash
cd /opt/rummy51/deploy && docker compose restart
```

השרת כולו - כשמסך הפתיחה של SSH אומר *System restart required*:

```bash
reboot
```

החיבור יתנתק. אחרי כדקה מתחברים שוב ובודקים עם `docker compose ps` שהכול
עלה. לא צריך להפעיל כלום ביד.

אם השרת לא חוזר ו-SSH לא עובד: בלוח הבקרה של Contabo יש **Restart**.

הקונסולה היא הדלת שאחריו, והיא מכובה: VNC Control בפאנל, סיסמה חדשה
שחייבים להגדיר, ואתחול שרק בו השינוי חל. מה שנפתח הוא לא טרמינל בדפדפן
אלא כתובת לתוכנת VNC, ומאחוריה ה-`login:` של המכונה עם סיסמת ה-root.
מרשת שיוצאים ממנה רק ב-80 וב-443 אי אפשר להגיע לשם בכלל.

## עצירה והפעלה

```bash
cd /opt/rummy51/deploy && docker compose stop
```

```bash
cd /opt/rummy51/deploy && docker compose up -d
```

> **אזהרה:** `docker compose down -v` **מוחק את מסד הנתונים** - ה-`-v`
> מוחק את ה-volumes. אף פעם לא `-v`.

## סודות (`.env`)

```bash
nano /opt/rummy51/deploy/.env
```

שמירה ב-Ctrl+O ואז Enter, יציאה ב-Ctrl+X. ואחרי כל שינוי:

```bash
cd /opt/rummy51/deploy && docker compose up -d
```

`up -d` ולא `restart`: אתחול לא קורא את `.env` מחדש, ו-`up -d` מחליף את
הקופסה שהשתנו לה המשתנים.

הסיסמה של מסד הנתונים, למשל בשביל DBeaver:

```bash
grep POSTGRES_PASSWORD /opt/rummy51/deploy/.env
```

## מסד הנתונים

`psql` בתוך הקופסה של Postgres (יציאה ב-`\q`):

```bash
cd /opt/rummy51/deploy && docker compose exec db psql -U rummy51 -d rummy51
```

הגרסה המדויקת - חשוב לגיבוי: מחשב שמשחזרים אליו צריך להיות לפחות באותה
גרסה:

```bash
cd /opt/rummy51/deploy && docker compose exec db psql -U rummy51 -d rummy51 -c "select version();"
```

גיבוי לקובץ על השרת:

```bash
cd /opt/rummy51/deploy && docker compose exec -T db pg_dump -U rummy51 -Fc rummy51 > /root/rummy51-$(date +%F).dump
```

והעתקה שלו למחשב הנייד - **את זה מריצים במחשב הנייד**, לא בשרת:

```bash
scp root@playrummy51.com:/root/rummy51-*.dump .
```

## תחזוקה

עדכוני מערכת (עדכוני אבטחה מותקנים ממילא לבד כל יום):

```bash
apt update && apt upgrade -y
```

האם צריך אתחול - אם הפקודה מדפיסה שם של קובץ, צריך:

```bash
ls /var/run/reboot-required
```

מקום בדיסק וזיכרון:

```bash
df -h / && free -h
```

כל בנייה משאירה Images ישנים. כמה מקום הם תופסים, ומחיקה של מה שלא בשימוש:

```bash
docker system df
```

```bash
docker image prune -f
```

## אבטחה

החומה וכללי הפורטים:

```bash
ufw status verbose
```

מי ניסה להתחבר ב-SSH ונכשל:

```bash
grep -E "Invalid user|Failed" /var/log/auth.log | tail -20
```
