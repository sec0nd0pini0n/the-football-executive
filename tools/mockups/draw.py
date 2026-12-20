"""Draws the direction mockups as web pages: python3 -I tools/mockups/draw.py <folder>
Shapes and made-up values only: no player, crest, competition logo or game graphic. Size: FM27's window in FM's own units on a 13-inch MacBook Air (M2), the reference screen. 17 units are 12 points there: the smallest text allowed."""
import os, sys
W, H = 2090, 1313          # two menu rows of 56 and 30, and 1227 for the page
NOTE = 'Concept mockup: proposed design, not an implemented feature. Every name and value is made up.'

THEMES = {
 'executive': dict(bg='#111512', panel='#202820', raise_='#29382E', field='#292D29', line='#3A443C', text='#EEECE5', head='#D8D0BD', mute='#A3A69F', accent='#B49A65', button='#B49A65', atext='#B49A65', onaccent='#111512', ok='#7EAA83', warn='#C6A46C', bad='#D98A81', comp='#B49A65'),
 'intelligence': dict(bg='#101827', panel='#202936', raise_='#2A3649', field='#182234', line='#33415A', text='#F1F3F6', head='#F1F3F6', mute='#A4AEBE', accent='#3978D5', button='#3370CB', atext='#7DAEF2', onaccent='#FFFFFF', ok='#6FB58A', warn='#D3B06B', bad='#E38C85', comp='#B49A65'),
 'matchday': dict(bg='#101010', panel='#1C1C1C', raise_='#292929', field='#292929', line='#3D3D3D', text='#F5F5F5', head='#F5F5F5', mute='#A6A6A6', accent='#F5F5F5', button='#F5F5F5', atext='#F5F5F5', onaccent='#101010', ok='#79C08A', warn='#E0B85C', bad='#EF8B83', comp='#3E8E7E'),
}
TYPE = {
 'executive': "--h:Georgia,serif;--b:'Helvetica Neue',Helvetica,sans-serif;--hw:400;--ht:none;--hs:0;--r:2px;--name:64px;--sec:25px",
 'intelligence': "--h:'Avenir Next',sans-serif;--b:'Avenir Next',sans-serif;--hw:600;--ht:none;--hs:-.01em;--r:8px;--name:54px;--sec:21px",
 'matchday': "--h:'DIN Condensed','Avenir Next Condensed',sans-serif;--b:'Helvetica Neue',Helvetica,sans-serif;--hw:700;--ht:uppercase;--hs:.01em;--r:0;--name:92px;--sec:31px",
}
CSS = '''
*{box-sizing:border-box;margin:0;padding:0}
body{width:2090px;height:1313px;overflow:hidden;background:var(--bg);color:var(--text);font:19px/1.35 var(--b);font-variant-numeric:tabular-nums;position:relative}
h1,h2,h3{font-family:var(--h);font-weight:var(--hw);text-transform:var(--ht);letter-spacing:var(--hs);color:var(--head)}
h1{font-size:var(--name);line-height:1}h2{font-size:var(--sec);line-height:1.1}
.m{color:var(--mute)}.s{font-size:17px}.ok{color:var(--ok)}.warn{color:var(--warn)}.bad{color:var(--bad)}.b{font-weight:600}.r{text-align:right}
.row{display:flex;align-items:center}.sp{flex:1}
.top{position:absolute;left:0;top:0;right:0;height:56px;background:var(--panel);border-bottom:1px solid var(--line);display:flex;align-items:center;padding:0 16px;z-index:5}
.arr{width:34px;height:34px;border:1px solid var(--line);display:grid;place-items:center;margin-right:6px;border-radius:var(--r);color:var(--mute)}
.crest{width:34px;height:40px;margin:0 22px 0 14px}
.nav{display:flex;height:56px;align-items:stretch}.nav span{display:flex;align-items:center;padding:0 15px;color:var(--text);font-size:19px;border-bottom:3px solid transparent;border-top:3px solid transparent}
.nav .on{border-bottom-color:var(--accent);font-weight:600}.nav .open{background:var(--raise)}
.tool{color:var(--mute);margin-left:22px;font-size:18px}
.date{margin:0 18px 0 26px;text-align:right;line-height:1.2;font-size:17px}
.go{height:40px;padding:0 26px;display:flex;align-items:center;background:var(--button);color:var(--onaccent);font-weight:600;border-radius:var(--r);width:214px;justify-content:space-between}
.second{position:absolute;left:0;right:0;top:56px;height:30px;background:var(--bg);border-bottom:1px solid var(--line);display:flex;align-items:center;padding:0 18px;font-size:17px;z-index:4}
.second span{margin-right:26px;color:var(--mute)}.second .on{color:var(--text);box-shadow:0 2px 0 var(--accent)}
.side{position:absolute;left:0;bottom:0;background:var(--panel);border-right:1px solid var(--line);padding:16px 0;z-index:3;display:flex;flex-direction:column}
.side .i{height:38px;display:flex;align-items:center;padding:0 20px;border-left:4px solid transparent;font-size:18px;white-space:nowrap}
.side .i svg{width:20px;height:20px;margin-right:14px;flex:none;stroke:var(--mute)}
.side .on{background:var(--raise);border-left-color:var(--accent);font-weight:600}.side .on svg{stroke:var(--accent)}
.side .sub{height:32px;padding-left:54px;color:var(--mute);font-size:17px}.side .sub.on{color:var(--text)}
.side .t{font:var(--hw) 22px/1.1 var(--h);text-transform:var(--ht);color:var(--head);padding:4px 24px 14px}
.side .foot{margin-top:auto;border-top:1px solid var(--line);padding-top:10px}
.page{position:absolute;right:0;bottom:0;padding:26px 36px 24px;display:flex;flex-direction:column}
.crumb{font-size:17px;color:var(--mute);margin-bottom:14px}.crumb b{color:var(--text);font-weight:500}
.mast{display:flex;align-items:center;margin-bottom:24px}
.mast .big{width:92px;height:108px;margin-right:28px}
.grid{flex:1;display:grid;gap:26px 34px;min-height:0}
.c{min-width:0;min-height:0;overflow:hidden}
.c h2{padding-bottom:11px;border-bottom:1px solid var(--line);margin-bottom:6px;display:flex;align-items:baseline;justify-content:space-between}
.c h2 em{font:400 17px var(--b);color:var(--mute);text-transform:none;letter-spacing:0}
table{width:100%;border-collapse:collapse}td,th{height:36px;padding:0 8px;text-align:right;font-weight:400;white-space:nowrap}th{color:var(--mute);font-size:17px;height:30px}
td.l,th.l{text-align:left}tr.me{background:var(--raise)}tr.me td:first-child{box-shadow:inset 4px 0 0 var(--accent)}
.lg{display:flex;justify-content:space-between;height:36px;align-items:center;border-bottom:1px solid var(--line)}.lg:last-child{border:0}
.bar{height:6px;background:var(--field);margin:4px 0 12px}.bar i{display:block;height:6px;background:var(--accent)}
.fig{font:var(--hw) 42px/1 var(--h);color:var(--head)}
.btn{display:inline-flex;align-items:center;height:42px;padding:0 22px;border:1px solid var(--line);border-radius:var(--r);margin-right:12px}.btn.p{background:var(--button);border-color:var(--accent);color:var(--onaccent);font-weight:600}
.drop{position:absolute;background:var(--panel);border:1px solid var(--line);box-shadow:0 18px 40px #0009;z-index:9;display:flex;padding:22px 10px 20px;border-radius:var(--r)}
.drop div{width:244px;padding:0 20px;border-right:1px solid var(--line)}.drop div:last-child{border:0}.drop p{height:36px;display:flex;align-items:center}.drop p.on{color:var(--atext);font-weight:600}.drop p.h{color:var(--mute);font-size:17px}
.note{position:absolute;left:0;right:0;bottom:0;height:34px;background:#000;color:#EEECE5;font:18px/34px 'Helvetica Neue',sans-serif;text-align:center;z-index:99}
.grid .c:nth-child(n+4) .lg{height:46px}.grid .c:nth-child(6) .bar{margin:7px 0 17px}
/* Football Intelligence: filled panels. Matchday: solid title blocks, competition colour as a band */
.intelligence .c{background:var(--panel);border-radius:8px;padding:18px 20px}.intelligence .grid{gap:20px}.intelligence .c h2{border:0;padding-bottom:6px}
.matchday .c h2{background:var(--text);color:#101010;border:0;padding:9px 14px 4px;margin-bottom:4px;align-items:center}.matchday .c h2 em{color:#3a3a3a}
.matchday .mast{background:linear-gradient(90deg,var(--comp) 0 14px,var(--raise) 14px);padding:20px 30px 16px 42px}
.matchday .c{background:var(--panel)}.matchday .c>*:not(h2){margin-left:14px;margin-right:14px}.matchday .c table{width:calc(100% - 28px)}.matchday .grid{gap:20px}
'''
def icon(k):
    p={'Club':'M4 20V9l6-5 6 5v11M8 20v-6h4v6','Squad':'M7 9a3 3 0 1 0 0-6 3 3 0 0 0 0 6M1 19c0-5 12-5 12 0M14 9a2.5 2.5 0 1 0 0-5M15 13c3 0 4 2 4 6','Tactics':'M3 3h14v14H3zM3 10h14M10 7a3 3 0 1 0 0 6 3 3 0 0 0 0-6','Recruitment':'M9 15A6 6 0 1 0 9 3a6 6 0 0 0 0 12M13.500 13.500 18 18','Transfers':'M3 7h13l-4-4M17 13H4l4 4','Development':'M3 17l5-6 4 3 5-9M13 5h4v4','Competitions':'M6 3h8v6a4 4 0 0 1-8 0zM10 13v4M6 17h8M6 5H3c0 3 1 4 3 4M14 5h3c0 3-1 4-3 4','Staff':'M10 9a3 3 0 1 0 0-6 3 3 0 0 0 0 6M4 18c0-6 12-6 12 0','Finance':'M3 17h14M5 17v-6M10 17V6M15 17V3','Media':'M3 4h14v12H3zM6 8h8M6 12h5'}[k]
    return f'<svg viewBox="0 0 20 20" fill="none" stroke-width="1.500"><path d="{p}"/></svg>'
CREST='<svg class="{}" viewBox="0 0 34 40"><path d="M2 3h30v18c0 9-8 14-15 17C10 35 2 30 2 21z" fill="var(--raise)" stroke="var(--comp)" stroke-width="1.500"/><path d="M17 3v35M2 17h30" stroke="var(--comp)" stroke-width="1"/></svg>'
SECT=['Club','Squad','Tactics','Recruitment','Transfers','Development','Competitions','Staff','Finance','Media']
CLUB=['Overview','Club profile','Club info','Club vision','Board','Supporters','Facilities','Affiliates','Records','History']

def top(on='Club', op=None, items=SECT):
    n=''.join(f'<span class="{"on" if s==on else ""} {"open" if s==op else ""}">{s}</span>' for s in items)
    return f'<div class="top"><div class="arr">‹</div><div class="arr">›</div>{CREST.format("crest")}<div class="nav">{n}</div><div class="sp"></div><span class="tool">Search</span><span class="tool">Saved pages</span><span class="tool">Settings</span><div class="date">Mon 19 April<br><span class="m">Match in 2 days</span></div><div class="go"><span>Continue</span><span>››</span></div></div>'
def club(x, y, cr=True):
    tab=''.join(f'<tr class="{"me" if i==3 else ""}"><td>{i+1}</td><td class="l">{"Your Club" if i==3 else "Club "+"ABCDEFGHIJKLMN"[i]}</td><td>32</td><td>{g}</td><td class="b">{p}</td></tr>' for i,(g,p) in enumerate([('+45',77),('+33',69),('+26',67),('+34',64),('+15',57),('+2',51),('+4',49),('−1',45),('−6',44),('−3',43),('−9',40),('−11',38),('−14',35),('−20',31)]))
    fx=''.join(f'<tr><td class="l m">{d}</td><td class="l">{t}</td><td class="m">{v}</td><td class="b {k}">{r}</td></tr>' for d,t,v,r,k in [('8 Apr','Club P','Away','Won 3–1','ok'),('11 Apr','Club E','Away','Won 3–2','ok'),('15 Apr','Club P','Home','Won 6–2','ok'),('18 Apr','Club C','Home','Won 3–0','ok'),('21 Apr','Club K','Home','19:45',''),('24 Apr','Club H','Neutral','17:15',''),('29 Apr','Club Q','Away','20:00',''),('2 May','Club H','Home','14:00',''),('9 May','Club L','Home','14:00',''),('12 May','Club G','Away','20:00',''),('16 May','Club B','Home','14:00',''),('19 May','Club M','Away','19:45',''),('23 May','Club A','Away','16:00',''),('30 May','Club N','Home','16:00','')])
    led=lambda L:''.join(f'<div class="lg"><span class="m">{a}</span><span class="{c}">{b}</span></div>' for a,b,c in L)
    cr=f'<div class="crumb">{"Club" if cr else ""} &nbsp;/&nbsp; <b>Overview</b></div>' if cr else ''
    return f'''<div class="page" style="left:{x}px;top:{y}px">{cr}
<div class="mast">{CREST.format("big")}<div><h1>Your Club</h1><div style="margin-top:12px" class="m">First division, 4th of 20 &nbsp; Founded 1901 &nbsp; National reputation</div></div><div class="sp"></div>
<div style="margin-right:64px"><div class="m s">Next match</div><h2 style="margin-top:8px">Club K, home</h2><div class="s" style="margin-top:6px">Wed 21 April, 19:45</div></div><div><div class="m s">Last five</div><div class="b ok" style="margin-top:8px;font-size:22px">Won 5</div><div class="s" style="margin-top:4px">18 scored, 6 against</div></div></div>
<div class="grid" style="grid-template-columns:1.150fr 1.150fr 1fr;grid-template-rows:auto 1fr">
<div class="c"><h2>League <em>Full table</em></h2><table><tr><th></th><th class="l">Club</th><th>Played</th><th>Diff.</th><th>Points</th></tr>{tab}</table></div>
<div class="c"><h2>Results and fixtures <em>Schedule</em></h2><table><tr><th class="l">Date</th><th class="l">Opponent</th><th></th><th></th></tr>{fx}</table></div>
<div class="c"><h2>Finances <em>Summary</em></h2><div style="display:flex;gap:56px;padding:16px 0 18px"><div><div class="m s">Transfer budget left</div><div class="fig" style="margin-top:8px">126M</div></div><div><div class="m s">Wage budget left, a year</div><div class="fig" style="margin-top:8px">8.2M</div></div></div>{led([('Spent on transfers this season','157M',''),('Wages committed, a year','143M',''),('Overall balance','88M',''),('Sponsorship this season','61M',''),('Projected at season end','94M','ok'),('Prize money this season','38M',''),('Match day income','29M',''),('Scouting budget left','349K',''),('Loans and debts','None','ok')])}</div>
<div class="c"><h2>Squad <em>First team</em></h2>{led([('Available','24 of 29','ok'),('Injured','3 players','warn'),('Suspended','1 player','warn'),('Contracts ending within a year','4 players','bad'),('Registered for the league','25 of 25','')])}</div>
<div class="c"><h2>Club vision <em>All targets</em></h2>{led([('Reach a European place','On course','ok'),('Develop young players','On course','ok'),('Stay within the wage budget','Close to the limit','warn'),('Reach the cup semi-final','Done','ok'),('Supporters','Very pleased','')])}</div>
<div class="c"><h2>Facilities <em>Details</em></h2><div style="margin-top:12px">{"".join(f'<div class="row"><span class="m">{a}</span><span class="sp"></span>{b}</div><div class="bar"><i style="width:{w}%"></i></div>' for a,b,w in [('Training','Superb',90),('Youth','Excellent',80),('Stadium','Very good',70),('Average attendance','31,200',96)])}</div></div></div></div>'''
def doc(theme, body, cls=''):
    v=';'.join(f'--{k.rstrip("_")}:{c}' for k,c in THEMES[theme].items())
    return f'<!doctype html><meta charset="utf-8"><style>:root{{{v};{TYPE[theme]}}}{CSS}</style><body class="{theme} {cls}">{body}<div class="note">{NOTE}</div>'
def side_club(w, y, full=True):
    it=''.join(f'<div class="i {"on" if n=="Overview" else ""}" style="padding-left:20px">{n}</div>' for n in CLUB)
    ft=''.join(f'<div class="i m" style="font-size:17px;height:34px">{n}</div>' for n in ['Messages','First team','Player database'])
    return f'<div class="side" style="width:{w}px;top:{y}px;bottom:34px"><div class="t">Club</div>{it}<div class="foot"><div class="i m" style="height:30px;font-size:17px">Your shortcuts</div>{ft}<div class="i m" style="font-size:17px">‹ &nbsp; Fold the menu</div></div></div>'
def hybrid(theme): return doc(theme, top()+side_club(224,56)+club(224,56))

def option_a():
    cols=[('Teams',['Overview','First team','Second team','Under 18s','Loans']),('Manage',['Registration','Captains','Shirt numbers','Discipline','Internationals']),('Dynamics',['Overview','Hierarchy','Social groups','Happiness','Promises']),('Youth',['Youth setup','Youth candidates','Mentoring'])]
    d=''.join('<div><p class="h">'+h+'</p>'+''.join(f'<p>{x}</p>' for x in L)+'</div>' for h,L in cols)
    s=''.join(f'<span class="{"on" if n=="Overview" else ""}">{n}</span>' for n in CLUB)
    return doc('executive', top(op='Squad')+f'<div class="second"><span style="color:var(--head);font-family:var(--h);font-size:19px">Club</span>{s}<div class="sp"></div><span>Messages</span><span>First team</span><span style="margin:0">Player database</span></div><div class="drop" style="left:247px;top:56px">{d}</div>'+club(0,86,False))
def option_b():
    it=''
    for n in SECT:
        it+=f'<div class="i {"on" if n=="Club" else ""}">{icon(n)}{n}</div>'
        if n=='Club': it+=''.join(f'<div class="i sub {"on" if c=="Overview" else ""}" style="border:0">{c}</div>' for c in CLUB)
    return doc('executive', top(items=[])+f'<div class="side" style="width:256px;top:56px;bottom:34px">{it}<div class="foot"><div class="i m" style="font-size:17px">‹ &nbsp; Fold the menu</div></div></div>'+club(256,56))
def states():
    def s(x,w,mode,title,txt):
        it=''
        if mode!='hidden':
            for n in SECT: it+=f'<div class="i {"on" if n=="Club" else ""}" style="{"padding-left:16px" if mode=="icons" else ""}">{icon(n)}{n if mode=="full" else ""}</div>'
            bar=f'<div class="side" style="position:absolute;left:0;top:44px;bottom:0;width:{w}px">{it}</div>'
        else: bar='<div style="position:absolute;left:0;top:44px;bottom:0;width:4px;background:var(--accent)"></div><div class="btn" style="position:absolute;left:18px;top:60px">› &nbsp; Menu</div>'
        tip='<div style="position:absolute;left:64px;top:142px;background:var(--raise);border:1px solid var(--line);padding:8px 16px;z-index:9">Tactics</div>' if mode=='icons' else ''
        left=w+30 if mode!='hidden' else 150
        lines=''.join(f'<div style="position:absolute;left:{left}px;right:30px;top:{90+i*54}px;height:1px;background:var(--line)"></div>' for i in range(9))
        return f'<div style="position:absolute;left:{x}px;top:170px;width:620px;height:600px;background:var(--bg);border:1px solid var(--line)"><div style="height:44px;background:var(--panel);border-bottom:1px solid var(--line)"></div>{bar}{tip}{lines}</div><div style="position:absolute;left:{x}px;top:796px;width:600px"><h2>{title}</h2><p style="margin-top:12px" class="m">{txt}</p></div>'
    return doc('executive','<h1 style="position:absolute;left:60px;top:66px;font-size:48px">One menu, three widths</h1>'+s(60,224,'full','Names, 224 units','The menu as it opens the first time. The open page has a gold edge, a lighter row and bold type.')+s(735,56,'icons','Signs, 56 units','The name appears when pointed at or reached with the keyboard. Every sign has a spoken name.')+s(1410,4,'hidden','Hidden','A gold line stays at the edge. The Menu button, the edge and the keyboard all bring it back. Your choice is kept.')
      +'<div style="position:absolute;left:60px;top:980px;right:60px;border-top:1px solid var(--line);padding-top:26px"><h2>Room left for the page, of 2090 units</h2><table style="width:1100px;margin-top:14px"><tr><th class="l">Menu</th><th>Page width</th><th>Share of the window</th></tr><tr><td class="l">Names</td><td>1866</td><td>89 %</td></tr><tr><td class="l">Signs</td><td>2034</td><td>97 %</td></tr><tr><td class="l">Hidden</td><td>2086</td><td>almost all</td></tr></table></div>')
def wide(body): return '<div style="position:absolute;inset:0 0 34px 0;padding:58px 72px">'+body+'</div>'
MODS=[('The Football Executive','sec0nd0pini0n','0.5.0-beta.1','0.5.0-beta.2','Update available','warn','Today, 09:12'),('Second Opinion Free','sec0nd0pini0n','Not installed','','Not installed','m','—'),('Second Opinion Paid','sec0nd0pini0n','0.8.0','0.8.0','Up to date','ok','Today, 09:12'),('Skin A','Its author','2.1.0','2.1.0','Up to date','ok','Today, 09:12'),('Skin B','Not known','Not known','Not known','Not known','m','Can’t be checked'),('Mod C','Its author','1.0.6','Not known','Not known','m','Can’t be checked')]
def launcher():
    rows=''.join(f'<tr><td class="l b" style="padding-left:0">{n}<div class="m s" style="font-weight:400">{a}</div></td><td>{i}</td><td>{l}</td><td class="l {c}" style="padding-left:34px">{s}</td><td class="m" style="padding-right:0">{t}</td></tr>' for n,a,i,l,s,c,t in MODS)
    quiet=''.join(f'<span style="margin-right:26px;white-space:nowrap">{x}</span>' for x in ['Online','Shuffle draft','National team','Manager profiles','Preferences','Quit'])
    return doc('executive', wide(f'''<div class="row" style="align-items:flex-end"><div><h1>The Football Executive</h1><div class="m" style="margin-top:14px;font-size:20px">Executive Launcher</div></div><div class="sp"></div><div class="r"><div>Version 0.5.0-beta.1 &nbsp; Beta channel</div><div class="m s" style="margin-top:6px">Last checked today, 09:12</div></div></div>
<div style="display:grid;grid-template-columns:760px 1fr;gap:72px;margin-top:46px;height:900px"><div>
<div style="background:var(--raise);border-left:4px solid var(--accent);padding:40px 44px;height:430px;display:flex;flex-direction:column"><div class="m">Continue career</div><h1 style="margin-top:18px;font-size:72px">Your Club</h1><div style="margin-top:18px;font-size:19px">19 April 2027, 4th in the first division</div><div class="m" style="margin-top:6px">Saved yesterday, 22:40</div><div class="sp"></div><div><span class="btn p" style="height:54px;font-size:19px;padding:0 40px">Continue career</span></div></div>
<div style="display:grid;grid-template-columns:1fr 1fr;gap:24px;margin-top:24px"><div style="background:var(--panel);padding:30px 34px;height:196px"><h2 style="font-size:30px">Load game</h2><p class="m" style="margin-top:12px">Open another saved career.</p></div><div style="background:var(--panel);padding:30px 34px;height:196px"><h2 style="font-size:30px">New career</h2><p class="m" style="margin-top:12px">Choose a club and start.</p></div></div>
<div class="m" style="margin-top:34px">{quiet}</div></div>
<div class="c" style="overflow:visible"><h2 style="font-size:30px">Installed mods <em>Open the Update Centre</em></h2>
<div style="display:flex;gap:58px;margin:24px 0 20px">{"".join(f'<div><span class="fig {c}">{n}</span><div class="m s" style="margin-top:8px">{t}</div></div>' for n,t,c in [(5,'found',''),(1,'update available','warn'),(2,'up to date','ok'),(2,'not known','m')])}</div>
<style>.mods td{{height:74px;border-top:1px solid var(--line)}}</style><table class="mods"><tr><th class="l" style="padding-left:0">Name</th><th>Installed</th><th>Latest</th><th class="l" style="padding-left:34px">State</th><th style="padding-right:0">Checked</th></tr>{rows}</table>
<p class="m s" style="margin-top:22px">“Not known” means that the mod gives no version, or no official place to ask. Nothing is guessed, and nothing is installed from here.</p></div></div>'''))
def updates():
    rows=''.join(f'<tr class="{"me" if k==0 else ""}"><td class="l b" style="padding-left:20px">{n}</td><td>{i}</td><td>{l}</td><td class="l" style="padding-left:34px">{ch}</td><td class="l {c}">{s}</td></tr>' for k,((n,a,i,l,s,c,t),ch) in enumerate(zip([m for m in MODS if m[2]!='Not installed'],['Beta','Stable','Stable','Not known','Not known'])))
    return doc('executive', wide(f'''<div class="crumb">Launcher &nbsp;/&nbsp; <b>Update Centre</b></div><div class="row"><h1>Update Centre</h1><div class="sp"></div><span class="m" style="margin-right:26px">Last checked today, 09:12</span><span class="btn" style="margin:0">Check for updates</span></div>
<div style="display:grid;grid-template-columns:1fr 720px;gap:64px;margin-top:40px"><div class="c"><style>.up td{{height:64px;border-top:1px solid var(--line)}}</style><table class="up"><tr><th class="l" style="padding-left:20px">Product</th><th>Installed</th><th>Latest</th><th class="l" style="padding-left:34px">Channel</th><th class="l">State</th></tr>{rows}</table>
<h2 style="margin-top:56px">Channels</h2><div class="lg" style="height:52px"><span>Stable</span><span class="m">Finished versions only</span></div><div class="lg" style="height:52px"><span class="b">Beta, chosen</span><span class="m">Test versions and finished ones</span></div><div class="lg" style="height:52px"><span>Experimental</span><span class="m">The newest, with faults to expect</span></div>
<p class="m" style="margin-top:26px">No connection? The last good answer stays, and the game starts as always.</p></div>
<div style="background:var(--panel);padding:38px 42px;height:820px;display:flex;flex-direction:column"><h2 style="font-size:34px">The Football Executive</h2><div style="display:flex;gap:70px;margin:28px 0 32px"><div><div class="m s">Installed</div><div style="font-size:24px;margin-top:6px">0.5.0-beta.1</div></div><div><div class="m s">Available</div><div style="font-size:24px;margin-top:6px" class="warn">0.5.0-beta.2</div></div><div><div class="m s">Tested on</div><div style="font-size:24px;margin-top:6px">FM 27.2</div></div></div>
<h2>What’s new</h2><div class="lg" style="height:50px"><span>Improved player dossier</span></div><div class="lg" style="height:50px"><span>Better navigation</span></div><div class="lg" style="height:50px"><span>Clearer contract page</span></div><div class="sp"></div><p class="m" style="margin-bottom:24px">The official page opens in your browser. You download and install the update yourself.</p><div><span class="btn p">Visit the official page</span><span class="btn">Release notes</span></div><div style="margin-top:14px"><span class="btn">Remind me later</span><span class="btn">Dismiss</span></div></div></div>
<div style="position:absolute;left:72px;bottom:36px;width:700px;background:var(--raise);border-left:4px solid var(--accent);padding:22px 28px;display:flex;align-items:center"><div><div class="b">The Football Executive 0.5.0-beta.2 is available</div><div class="m s" style="margin-top:5px">The small notice as it appears in the game, once per session</div></div><div class="sp"></div><span class="btn" style="margin:0">View</span></div>'''))
PAGES={'navigation-a-top-bar':option_a,'navigation-b-sidebar':option_b,'navigation-c-hybrid':lambda:hybrid('executive'),'navigation-menu-states':states,'theme-football-intelligence':lambda:hybrid('intelligence'),'theme-matchday':lambda:hybrid('matchday'),'executive-launcher':launcher,'update-centre':updates}
if __name__=='__main__':
    out=sys.argv[1]; os.makedirs(out,exist_ok=True)
    for n,f in PAGES.items(): open(os.path.join(out,n+'.html'),'w').write(f())
