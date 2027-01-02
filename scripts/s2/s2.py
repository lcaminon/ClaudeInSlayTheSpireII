import sys,os,json,time,urllib.request,re
sys.stdout.reconfigure(encoding='utf-8')
U="http://localhost:15526/api/v1/singleplayer"
LOGS=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","..","Logs")
def send(r,timeout):
    try: return json.load(urllib.request.urlopen(r,timeout=timeout))
    except urllib.error.HTTPError as e: return json.load(e)
    except (urllib.error.URLError,ConnectionError) as e: raise SystemExit(f"NO BRIDGE: game closed or still loading ({e})")
def get():
    return send(U+"?format=json",30)
def post(b):
    b={"wait":True,"format":"compact",**b}
    r=urllib.request.Request(U,json.dumps(b).encode(),{"Content-Type":"application/json"})
    return send(r,150)
def clean(s):
    s=s.replace('\r','')
    s=re.sub(r'\n\s*\n+','\n',s); s=re.sub(r'  Future paths:.*\n','',s); s=re.sub(r'\[(\w+_)?(energy_icon|star_icon)\.png\]','(E)',s)
    s=re.sub(r'## Path Taken\n.*\n','',s); s=s.replace('# Game State: ','== ').replace('## Player (You)\n','')
    return s
ONE={"claim":("claim_reward","index"),"pick":("select_card_reward","card_index"),"node":("choose_map_node","index"),"event":("choose_event_option","index"),"rest":("choose_rest_option","index"),"buy":("shop_purchase","index"),"card":("select_card","index"),"hand":("combat_select_card","card_index"),"relic":("select_relic","index"),"chest":("claim_treasure_relic","index"),"bundle":("select_bundle","index"),"toss":("discard_potion","slot")}
ZERO={"skip":"skip_card_reward","go":"proceed","ok":"confirm_selection","cancel":"cancel_selection","handok":"combat_confirm_selection","talk":"advance_dialogue","bundlecancel":"cancel_bundle_selection","xygo":"crystal_sphere_proceed","bundleok":"confirm_bundle_selection","skiprelic":"skip_relic_selection"}
def target(t,en):
    return en[int(t)] if t.isdigit() else t
def enemies():
    g=get(); trace(g)
    return [e["entity_id"] for e in g.get("battle",{}).get("enemies",[])]
def trace(g):
    b=g.get("battle"); q=g.get("player",{})
    if not b: return
    j=open(os.path.join(LOGS,"journal"),encoding="utf-8").read().strip()
    hand=", ".join(f"{c.get('name')}({c.get('cost')})" for c in q.get("hand",[]))
    en=" / ".join(f"{e.get('name')} {e.get('hp')}hp {e.get('block')}blk ["+", ".join(str(i.get('label') or i.get('type')) for i in e.get("intents",[]))+"]{"+", ".join(f"{x.get('name')} {x.get('amount')}" for x in e.get("status",[]))+"}" for e in b.get("enemies",[]))
    st=", ".join(f"{x.get('name')} {x.get('amount')}" for x in q.get("status",[]))
    pets=", ".join(f"{x.get('name')} {x.get('hp')}" for x in (q.get("pets") or []))
    pots=", ".join(str(x.get('name')) for x in (q.get("potions") or []))
    w=" ".join(a for a in sys.argv[1:] if a.startswith(("p ","pot ")))
    res=" ".join(f"{k} {q[k]}" for k in("stars",) if q.get(k) is not None)
    if q.get("orbs") is not None: res+=f" orbs {len(q['orbs'])}/{q.get('orb_slots')}: "+", ".join(str(x.get("name")) for x in q["orbs"])
    piles=f"draw {q.get('draw_pile_count')} disc {q.get('discard_pile_count')} exh {q.get('exhaust_pile_count')}"
    path=re.sub(r"^/([a-z])/",lambda m:m[1].upper()+":/",j)
    open(re.sub(r"\.md$","",path)+".trace.txt","a",encoding="utf-8").write(f"F{g.get('run',{}).get('floor')} R{b.get('round')} | HP {q.get('hp')}/{q.get('max_hp')} blk {q.get('block')} en {q.get('energy')} | {res} | {piles} | {st} | pets: {pets} | pot: {pots} | hand: {hand} | {en} | -> {w}\n")
def body(cmd):
    w=cmd.split(); v=w[0]
    if v in ONE: return {"action":ONE[v][0],ONE[v][1]:int(w[1])}
    if v in ZERO: return {"action":ZERO[v]}
    if v=="menu": return {"action":"menu_select","option":w[1]}
    if v=="wait": return {"action":"wait","until":w[1] if len(w)>1 else "idle","timeout_ms":30000}
    if v=="pot":
        n,_,g=(w[1]+(w[2] if len(w)>2 else "")).partition("@"); b={"action":"use_potion","slot":int(n)}
        en=enemies()
        if g: b["target"]=target(g,en)
        return b
    if v=="tool": return {"action":"crystal_sphere_set_tool","tool":w[1]}
    if v=="xy": return {"action":"crystal_sphere_click_cell","x":int(w[1]),"y":int(w[2])}
    if v=="p":
        en=enemies(); plays=[];end=draw=False
        for t in w[1:]:
            if t=="end": end=True;continue
            if t=="+": draw=True;continue
            n,_,g=t.partition("@"); st={"potion":int(n[3:])} if n.startswith("pot") else {"card":n}
            if g: st["target"]=target(g,en)
            plays.append(st)
        return {"action":"play_turn","plays":plays,"end_turn":end,"continue_on_draw":draw}
    raise SystemExit("unknown "+cmd)
def showmap():
    m=get().get("map"); rows={}
    if not m: print("(no map on this screen)"); return
    print("BOSS:",json.dumps(m.get("bosses") or m.get("boss"),ensure_ascii=False))
    for n in m["nodes"]: rows.setdefault(n["row"],[]).append(n)
    for r in sorted(rows):
        print(r," ".join(f"{n['type'][:5]}({n['col']})>{'/'.join(str(c[0] if isinstance(c,list) else c.get('col')) for c in n.get('children',[]))}" for n in sorted(rows[r],key=lambda n:n['col'])))
last=None
for c in sys.argv[1:]:
    if c=="map": showmap();continue
    if c=="state": last=post({"action":"wait","until":"idle","timeout_ms":8000}).get("state");continue
    if c=="full": last=json.loads(json.dumps(urllib.request.urlopen(U+"?format=markdown").read().decode()));continue
    if c.startswith("node"):
        w=c.split(); o=[n for n in ((get().get("map") or {}).get("next_options") or []) if str(n.get("index"))==w[1]]
        t=str(o[0].get("type","")).lower() if o else "none"
        if len(w)<3 or not t.startswith(w[2].lower()): raise SystemExit(f"REFUSED: node {w[1]} is '{t}'. Write the wanted type: node {w[1]} <type>")
        c=" ".join(w[:2])
    b_=body(c); chest=False
    if c.startswith("node"):
        o=[n for n in ((get().get("map") or {}).get("next_options") or []) if n.get("index")==b_.get("index")]
        chest=bool(o) and "treasure" in str(o[0].get("type","")).lower()
    if chest:
        b_={**b_,"wait":False}
    r=post(b_); last=r.get("state",last)
    if chest: time.sleep(10); print("(chest: waited 10 s without reading the state)")
    if c.startswith("node") and r.get("status")!="error":
        for _ in range(15):
            last=post({"action":"wait","until":"idle","timeout_ms":5000}).get("state",last)
            if "state: map" not in (last or "").lower(): break
            time.sleep(.4)
    for k in r.get("log",[]): print("-",k)
    print(">",c,":",r.get("message",""),r.get("error",""),("STOP: "+r["stopped"]) if r.get("stopped") else "",("["+r["settled"]+"]") if r.get("settled") not in("ok",None) else "")
    if r.get("status")=="error" or (r.get("stopped") and c!=sys.argv[-1]): break
def dedupe(t):
    f=os.path.join(LOGS,"seen.txt")
    j=open(os.path.join(LOGS,"journal"),encoding="utf-8").read().strip()
    old=open(f,encoding='utf-8').read().split('\n') if os.path.exists(f) else []
    if old[:1]!=[j]: old=[j]; open(f,'w',encoding='utf-8').write(j+'\n')
    seen=set(old)
    if "First seen:" not in t: return t
    a,b=t.split("First seen:",1); new=[l for l in b.strip().split('\n') if re.sub(r'\d+','N',l) not in seen]
    open(f,'a',encoding='utf-8').write("".join(re.sub(r'\d+','N',l)+'\n' for l in new))
    return a+("First seen:\n"+"\n".join(new) if new else "")
if last: print(dedupe(clean(last if isinstance(last,str) else json.dumps(last,ensure_ascii=False))))
